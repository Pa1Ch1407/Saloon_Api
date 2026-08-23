using Saloon.Domain.Enums;

namespace Saloon.Domain.Entities;

public class Appointment
{
    public Guid id { get; set; } = Guid.NewGuid();
    /// <summary>Human-friendly reference shown in SMS/WhatsApp, e.g. SLN-8F3A21.</summary>
    public string BookingReference { get; set; } = NewReference();

    public Guid? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    /// <summary>Populated for walk-ins where no customer account exists.</summary>
    public string? WalkInName { get; set; }
    public string? WalkInMobile { get; set; }

    public Guid ServiceId { get; set; }
    public SalonService Service { get; set; } = default!;

    public Guid StylistId { get; set; }
    public Stylist Stylist { get; set; } = default!;
    /// <summary>True when the customer picked the stylist rather than letting us auto-assign.</summary>
    public bool IsStylistPreferred { get; set; }

    public DateOnly AppointmentDate { get; set; }
    public TimeOnly StartTime { get; set; }
    /// <summary>Includes the service buffer, so overlap checks are exact.</summary>
    public TimeOnly EndTime { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Confirmed;
    public BookingSource Source { get; set; } = BookingSource.Online;

    public decimal Price { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public Guid? CouponId { get; set; }
    public Coupon? Coupon { get; set; }

    public string? Notes { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ModifiedAt { get; set; }

    public DateTime StartOn => AppointmentDate.ToDateTime(StartTime);

    public static string NewReference() => $"SLN-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

    public static readonly AppointmentStatus[] BlockingStatuses =
    [
        AppointmentStatus.Pending,
        AppointmentStatus.Confirmed,
        AppointmentStatus.InProgress
    ];
}
