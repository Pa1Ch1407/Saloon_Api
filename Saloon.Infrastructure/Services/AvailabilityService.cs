using Microsoft.EntityFrameworkCore;
using Saloon.Application.Common;
using Saloon.Application.Interfaces;
using Saloon.Domain.Common;
using Saloon.Domain.Entities;

namespace Saloon.Infrastructure.Services;

/// <summary>
/// The booking rules engine. Every "is this slot free?" question in the system
/// funnels through here so the rules cannot drift between endpoints.
/// </summary>
public class AvailabilityService(IApplicationDbContext db, IDateTimeProvider clock) : IAvailabilityService
{
    public async Task<IReadOnlyList<TimeSlot>> GetSlotsForStylistAsync(
        Guid stylistId, Guid serviceId, DateOnly date, CancellationToken ct)
    {
        var service = await LoadServiceAsync(serviceId, ct);

        var stylist = await db.Stylists.AsNoTracking()
            .Include(s => s.WorkingHours)
            .Include(s => s.Leaves)
            .Include(s => s.Skills)
            .FirstOrDefaultAsync(s => s.id == stylistId && s.IsActive, ct);

        if (stylist is null) return [];

        var booked = await LoadBookedAsync([stylistId], date, ct);
        return BuildSlots(stylist, service, date, booked.GetValueOrDefault(stylistId, []));
    }

    public async Task<IReadOnlyList<StylistAvailability>> GetSlotsForServiceAsync(
        Guid serviceId, DateOnly date, CancellationToken ct)
    {
        var service = await LoadServiceAsync(serviceId, ct);

        var stylists = await db.Stylists.AsNoTracking()
            .Include(s => s.WorkingHours)
            .Include(s => s.Leaves)
            .Include(s => s.Skills)
            .Where(s => s.IsActive && s.Skills.Any(k => k.ServiceId == serviceId))
            .ToListAsync(ct);

        if (stylists.Count == 0) return [];

        var booked = await LoadBookedAsync(stylists.Select(s => s.id).ToList(), date, ct);

        return stylists
            .Select(s => new StylistAvailability(s.id, s.Name,
                BuildSlots(s, service, date, booked.GetValueOrDefault(s.id, []))))
            .Where(a => a.Slots.Count > 0)
            .OrderBy(a => a.StylistName)
            .ToList();
    }

    public async Task<Stylist?> FindAvailableStylistAsync(
        Guid serviceId, DateOnly date, TimeOnly start, CancellationToken ct)
    {
        var service = await LoadServiceAsync(serviceId, ct);

        var stylists = await db.Stylists
            .Include(s => s.WorkingHours)
            .Include(s => s.Leaves)
            .Include(s => s.Skills)
            .Where(s => s.IsActive && s.Skills.Any(k => k.ServiceId == serviceId))
            .ToListAsync(ct);

        if (stylists.Count == 0) return null;

        var booked = await LoadBookedAsync(stylists.Select(s => s.id).ToList(), date, ct);
        var end = start.AddMinutes(service.TotalBlockMinutes);

        // Prefer the most proficient stylist with the lightest day, so work spreads evenly.
        return stylists
            .Where(s => IsFree(s, date, start, end, booked.GetValueOrDefault(s.id, [])))
            .OrderByDescending(s => s.Skills.First(k => k.ServiceId == serviceId).ProficiencyLevel)
            .ThenBy(s => booked.GetValueOrDefault(s.id, []).Count)
            .FirstOrDefault();
    }

    public async Task EnsureSlotIsBookableAsync(
        Guid stylistId, Guid serviceId, DateOnly date, TimeOnly start, Guid? excludeAppointmentId, CancellationToken ct)
    {
        var service = await LoadServiceAsync(serviceId, ct);
        var end = start.AddMinutes(service.TotalBlockMinutes);

        EnsureWithinBookingWindow(date, start);

        var stylist = await db.Stylists.AsNoTracking()
            .Include(s => s.WorkingHours)
            .Include(s => s.Leaves)
            .Include(s => s.Skills)
            .FirstOrDefaultAsync(s => s.id == stylistId, ct)
            ?? throw new NotFoundException("Stylist", stylistId);

        if (!stylist.IsActive)
            throw new BusinessRuleException($"{stylist.Name} is not currently taking appointments.");

        if (!stylist.Skills.Any(k => k.ServiceId == serviceId))
            throw new BusinessRuleException($"{stylist.Name} does not offer {service.Name}.");

        if (stylist.Leaves.Any(l => l.Covers(date)))
            throw new BusinessRuleException($"{stylist.Name} is on leave on {date:dd MMM yyyy}.");

        var workingHour = stylist.WorkingHours.FirstOrDefault(w => w.DayOfWeek == date.DayOfWeek);
        if (workingHour is null || !workingHour.IsWorkingDay)
            throw new BusinessRuleException($"{stylist.Name} does not work on {date.DayOfWeek}s.");

        if (start < workingHour.StartTime || end > workingHour.EndTime)
            throw new BusinessRuleException(
                $"The salon takes {service.Name} bookings between {workingHour.StartTime:HH\\:mm} and {workingHour.EndTime:HH\\:mm} on {date.DayOfWeek}s.");

        if (workingHour.CoversBreak(start, end))
            throw new BusinessRuleException($"{stylist.Name} is on a break at that time.");

        var booked = (await LoadBookedAsync([stylistId], date, ct)).GetValueOrDefault(stylistId, []);
        if (excludeAppointmentId is { } excludeId)
            booked = booked.Where(b => b.AppointmentId != excludeId).ToList();

        if (booked.Any(b => start < b.End && end > b.Start))
            throw new ConflictException("That time slot is already booked. Please choose another slot.");
    }

    // ---------- helpers ----------

    private async Task<SalonService> LoadServiceAsync(Guid serviceId, CancellationToken ct)
        => await db.Services.AsNoTracking().FirstOrDefaultAsync(s => s.id == serviceId, ct)
           ?? throw new NotFoundException("Service", serviceId);

    private void EnsureWithinBookingWindow(DateOnly date, TimeOnly start)
    {
        var startsOn = date.ToDateTime(start);
        var now = clock.LocalNow;

        if (startsOn < now)
            throw new BusinessRuleException("That time has already passed.");

        if ((startsOn - now).TotalMinutes < BusinessRules.MinimumLeadTimeMinutes)
            throw new BusinessRuleException(
                $"Appointments must be booked at least {BusinessRules.MinimumLeadTimeMinutes} minutes in advance.");

        if (date > clock.Today.AddDays(BusinessRules.MaximumAdvanceBookingDays))
            throw new BusinessRuleException(
                $"Appointments can only be booked up to {BusinessRules.MaximumAdvanceBookingDays} days in advance.");
    }

    private record BookedSlot(Guid AppointmentId, TimeOnly Start, TimeOnly End);

    private async Task<Dictionary<Guid, List<BookedSlot>>> LoadBookedAsync(
        IReadOnlyList<Guid> stylistIds, DateOnly date, CancellationToken ct)
    {
        var rows = await db.Appointments.AsNoTracking()
            .Where(a => stylistIds.Contains(a.StylistId)
                        && a.AppointmentDate == date
                        && Appointment.BlockingStatuses.Contains(a.Status))
            .Select(a => new { a.StylistId, a.id, a.StartTime, a.EndTime })
            .ToListAsync(ct);

        return rows
            .GroupBy(r => r.StylistId)
            .ToDictionary(g => g.Key,
                g => g.Select(r => new BookedSlot(r.id, r.StartTime, r.EndTime)).ToList());
    }

    private List<TimeSlot> BuildSlots(Stylist stylist, SalonService service, DateOnly date, List<BookedSlot> booked)
    {
        var slots = new List<TimeSlot>();

        if (stylist.Leaves.Any(l => l.Covers(date))) return slots;

        var workingHour = stylist.WorkingHours.FirstOrDefault(w => w.DayOfWeek == date.DayOfWeek);
        if (workingHour is null || !workingHour.IsWorkingDay) return slots;

        var block = service.TotalBlockMinutes;
        var now = clock.LocalNow;
        var earliest = now.AddMinutes(BusinessRules.MinimumLeadTimeMinutes);

        for (var cursor = workingHour.StartTime;
             cursor.AddMinutes(block) <= workingHour.EndTime;
             cursor = cursor.AddMinutes(BusinessRules.SlotIntervalMinutes))
        {
            var end = cursor.AddMinutes(block);

            if (date.ToDateTime(cursor) < earliest) continue;
            if (workingHour.CoversBreak(cursor, end)) continue;
            if (booked.Any(b => cursor < b.End && end > b.Start)) continue;

            slots.Add(new TimeSlot(cursor, end));
        }

        return slots;
    }

    private bool IsFree(Stylist stylist, DateOnly date, TimeOnly start, TimeOnly end, List<BookedSlot> booked)
    {
        if (stylist.Leaves.Any(l => l.Covers(date))) return false;

        var workingHour = stylist.WorkingHours.FirstOrDefault(w => w.DayOfWeek == date.DayOfWeek);
        if (workingHour is null || !workingHour.IsWorkingDay) return false;
        if (start < workingHour.StartTime || end > workingHour.EndTime) return false;
        if (workingHour.CoversBreak(start, end)) return false;

        return !booked.Any(b => start < b.End && end > b.Start);
    }
}
