namespace Saloon.Domain.Common;

/// <summary>
/// Booking policy constants. Kept in the domain so both the API and the tests
/// assert against a single source of truth.
/// </summary>
public static class BusinessRules
{
    /// <summary>Slot grid granularity in minutes.</summary>
    public const int SlotIntervalMinutes = 15;

    /// <summary>A booking must start at least this far in the future.</summary>
    public const int MinimumLeadTimeMinutes = 60;

    /// <summary>Customers cannot book further ahead than this.</summary>
    public const int MaximumAdvanceBookingDays = 60;

    /// <summary>Free cancellation window before the appointment start.</summary>
    public const int FreeCancellationHours = 4;

    /// <summary>Maximum active (future, non-cancelled) bookings a customer may hold.</summary>
    public const int MaxActiveBookingsPerCustomer = 3;

    /// <summary>OTP settings.</summary>
    public const int OtpLength = 6;
    public const int OtpValidityMinutes = 5;
    public const int OtpMaxVerifyAttempts = 5;
    public const int OtpResendCooldownSeconds = 60;
}
