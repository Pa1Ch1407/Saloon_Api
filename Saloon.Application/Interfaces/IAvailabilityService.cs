using Saloon.Domain.Entities;

namespace Saloon.Application.Interfaces;

public record TimeSlot(TimeOnly Start, TimeOnly End)
{
    public bool Overlaps(TimeOnly otherStart, TimeOnly otherEnd) => Start < otherEnd && End > otherStart;
    public override string ToString() => $"{Start:HH\\:mm}-{End:HH\\:mm}";
}

public record StylistAvailability(Guid StylistId, string StylistName, IReadOnlyList<TimeSlot> Slots);

/// <summary>
/// Owns every "can this be booked?" decision: working hours, leave, buffers,
/// double-booking and the advance-booking window.
/// </summary>
public interface IAvailabilityService
{
    Task<IReadOnlyList<TimeSlot>> GetSlotsForStylistAsync(Guid stylistId, Guid serviceId, DateOnly date, CancellationToken ct);

    Task<IReadOnlyList<StylistAvailability>> GetSlotsForServiceAsync(Guid serviceId, DateOnly date, CancellationToken ct);

    /// <summary>Picks the best free stylist for the slot, or null when nobody is available.</summary>
    Task<Stylist?> FindAvailableStylistAsync(Guid serviceId, DateOnly date, TimeOnly start, CancellationToken ct);

    /// <summary>Throws a BusinessRuleException/ConflictException describing exactly why the slot is not bookable.</summary>
    Task EnsureSlotIsBookableAsync(Guid stylistId, Guid serviceId, DateOnly date, TimeOnly start, Guid? excludeAppointmentId, CancellationToken ct);
}
