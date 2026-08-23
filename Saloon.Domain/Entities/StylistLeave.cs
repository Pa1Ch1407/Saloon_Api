namespace Saloon.Domain.Entities;

public class StylistLeave
{
    public Guid id { get; set; } = Guid.NewGuid();
    public Guid StylistId { get; set; }
    public Stylist Stylist { get; set; } = default!;

    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public string? Reason { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool Covers(DateOnly date) => IsApproved && date >= FromDate && date <= ToDate;
}
