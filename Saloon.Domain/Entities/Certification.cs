using Saloon.Domain.Common;

namespace Saloon.Domain.Entities;

public class Certification : BaseEntity
{
    public Guid? StylistId { get; set; }
    public Stylist? Stylist { get; set; }

    public string Title { get; set; } = default!;
    public string? IssuedBy { get; set; }
    public int? IssuedYear { get; set; }
    public string? ImageUrl { get; set; }
}
