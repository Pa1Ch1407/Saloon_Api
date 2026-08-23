using Saloon.Domain.Common;

namespace Saloon.Domain.Entities;

public class Review : BaseEntity
{
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = default!;
    public Guid? AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }
    public Guid? StylistId { get; set; }
    public Stylist? Stylist { get; set; }

    public int Rating { get; set; }
    public string? Comment { get; set; }
    /// <summary>Moderation flag - only approved reviews surface on the home page.</summary>
    public bool IsApproved { get; set; }
    public bool IsFeatured { get; set; }
}
