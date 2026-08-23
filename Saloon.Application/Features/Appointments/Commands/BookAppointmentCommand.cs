using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Saloon.Application.Common;
using Saloon.Application.DTOs;
using Saloon.Application.Features.Appointments.Queries;
using Saloon.Application.Interfaces;
using Saloon.Domain.Common;
using Saloon.Domain.Entities;
using Saloon.Domain.Enums;

namespace Saloon.Application.Features.Appointments.Commands;

/// <summary>
/// Customer booking flow: service -> (optional) stylist -> date -> slot -> confirm.
/// StylistId is a *preference*; if the stylist is not skilled or not free we
/// transparently reassign, which matches the note shown in the UI.
/// </summary>
public record BookAppointmentCommand(
    Guid ServiceId,
    Guid? PreferredStylistId,
    DateOnly Date,
    TimeOnly StartTime,
    string? CouponCode,
    string? Notes) : IRequest<AppointmentDto>;

public class BookAppointmentValidator : AbstractValidator<BookAppointmentCommand>
{
    public BookAppointmentValidator()
    {
        RuleFor(x => x.ServiceId).NotEmpty();
        RuleFor(x => x.Date).NotEmpty();
        RuleFor(x => x.CouponCode).MaximumLength(30);
        RuleFor(x => x.Notes).MaximumLength(500);

        RuleFor(x => x.StartTime)
            .Must(t => t.Minute % BusinessRules.SlotIntervalMinutes == 0 && t.Second == 0)
            .WithMessage($"Start time must fall on a {BusinessRules.SlotIntervalMinutes} minute boundary.");
    }
}

public class BookAppointmentHandler(
    IApplicationDbContext db,
    IAvailabilityService availability,
    INotificationDispatcher notifications,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IRequestHandler<BookAppointmentCommand, AppointmentDto>
{
    public async Task<AppointmentDto> Handle(BookAppointmentCommand request, CancellationToken ct)
    {
        var customerId = currentUser.CustomerId
            ?? throw new ForbiddenException("Please sign in to book an appointment.");

        var service = await db.Services.Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.id == request.ServiceId && s.IsActive, ct)
            ?? throw new NotFoundException("Service", request.ServiceId);

        await EnsureCustomerQuotaAsync(customerId, ct);

        // Resolve the stylist: honour the preference when possible, otherwise auto-assign.
        Stylist stylist;
        var preferred = false;

        if (request.PreferredStylistId is { } preferredId)
        {
            var candidate = await db.Stylists.FirstOrDefaultAsync(s => s.id == preferredId && s.IsActive, ct)
                ?? throw new NotFoundException("Stylist", preferredId);

            var isFree = await IsStylistBookableAsync(candidate.id, service.id, request.Date, request.StartTime, ct);
            if (isFree)
            {
                stylist = candidate;
                preferred = true;
            }
            else
            {
                stylist = await availability.FindAvailableStylistAsync(service.id, request.Date, request.StartTime, ct)
                    ?? throw new ConflictException("That time slot is no longer available. Please pick another slot.");
            }
        }
        else
        {
            stylist = await availability.FindAvailableStylistAsync(service.id, request.Date, request.StartTime, ct)
                ?? throw new ConflictException("No stylist is available for that time slot. Please pick another slot.");
        }

        // Final authoritative check - also re-run inside the transaction below.
        await availability.EnsureSlotIsBookableAsync(stylist.id, service.id, request.Date, request.StartTime, null, ct);

        var endTime = request.StartTime.AddMinutes(service.TotalBlockMinutes);
        var (discount, coupon) = await ResolveCouponAsync(request.CouponCode, service.Price, ct);

        var appointment = new Appointment
        {
            BookingReference = Appointment.NewReference(),
            CustomerId = customerId,
            ServiceId = service.id,
            StylistId = stylist.id,
            IsStylistPreferred = preferred,
            AppointmentDate = request.Date,
            StartTime = request.StartTime,
            EndTime = endTime,
            Status = AppointmentStatus.Confirmed,
            Source = BookingSource.Online,
            Price = service.Price,
            DiscountAmount = discount,
            FinalAmount = service.Price - discount,
            CouponId = coupon?.id,
            Notes = request.Notes,
            CreatedAt = clock.UtcNow
        };

        db.Appointments.Add(appointment);
        if (coupon is not null) coupon.TimesUsed++;

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // The unique index on (StylistId, AppointmentDate, StartTime) is the
            // last line of defence against two concurrent bookings.
            throw new ConflictException("That slot was just taken by another customer. Please pick another slot.");
        }

        await notifications.SendBookingConfirmationAsync(appointment.id, ct);

        return await db.Appointments.AsNoTracking()
            .Where(a => a.id == appointment.id)
            .Select(AppointmentProjection.Map)
            .FirstAsync(ct);
    }

    private async Task EnsureCustomerQuotaAsync(Guid customerId, CancellationToken ct)
    {
        var today = clock.Today;
        var activeCount = await db.Appointments.CountAsync(
            a => a.CustomerId == customerId
                 && a.AppointmentDate >= today
                 && Appointment.BlockingStatuses.Contains(a.Status), ct);

        if (activeCount >= BusinessRules.MaxActiveBookingsPerCustomer)
            throw new BusinessRuleException(
                $"You already have {activeCount} upcoming appointments. Cancel one before booking another.");
    }

    private async Task<bool> IsStylistBookableAsync(Guid stylistId, Guid serviceId, DateOnly date, TimeOnly start, CancellationToken ct)
    {
        try
        {
            await availability.EnsureSlotIsBookableAsync(stylistId, serviceId, date, start, null, ct);
            return true;
        }
        catch (AppException)
        {
            return false;
        }
    }

    private async Task<(decimal Discount, Coupon? Coupon)> ResolveCouponAsync(string? code, decimal price, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(code)) return (0m, null);

        var normalised = code.Trim().ToUpperInvariant();
        var coupon = await db.Coupons.FirstOrDefaultAsync(c => c.Code == normalised, ct)
            ?? throw new NotFoundException("Coupon", normalised);

        if (!coupon.IsRedeemable(clock.UtcNow, price))
            throw new BusinessRuleException("This coupon is not valid for this booking.");

        return (coupon.CalculateDiscount(price), coupon);
    }
}
