using Saloon.Domain.Enums;

namespace Saloon.Application.DTOs;

public record SlotDto(TimeOnly Start, TimeOnly End)
{
    public string Label => $"{Start:HH\\:mm} - {End:HH\\:mm}";
}

public record StylistSlotsDto(Guid StylistId, string StylistName, string? ImageUrl, IReadOnlyList<SlotDto> Slots);

public record AvailabilityDto(Guid ServiceId, string ServiceName, DateOnly Date, IReadOnlyList<StylistSlotsDto> Stylists);

public record AppointmentDto(
    Guid Id,
    string BookingReference,
    Guid? CustomerId,
    string CustomerName,
    string? CustomerMobile,
    Guid ServiceId,
    string ServiceName,
    Guid StylistId,
    string StylistName,
    bool IsStylistPreferred,
    DateOnly AppointmentDate,
    TimeOnly StartTime,
    TimeOnly EndTime,
    AppointmentStatus Status,
    BookingSource Source,
    decimal Price,
    decimal DiscountAmount,
    decimal FinalAmount,
    string? Notes,
    string? CancellationReason,
    DateTime CreatedAt)
{
    /// <summary>Communicates the "your stylist may change" policy to the client.</summary>
    public string StylistNote => IsStylistPreferred
        ? "Preferred stylist - may be reassigned if unavailable on the day."
        : "Stylist assigned automatically based on skill and availability.";
}

public record AdminDashboardDto(
    DateOnly Date,
    int TodaysAppointments,
    int CompletedToday,
    int PendingToday,
    int CancelledToday,
    int WalkInsToday,
    decimal RevenueToday,
    int UpcomingSevenDays,
    IReadOnlyList<AppointmentDto> TodaysSchedule);
