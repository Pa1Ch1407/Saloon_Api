using Saloon.Domain.Common;
using Saloon.Domain.Enums;

namespace Saloon.Domain.Entities;

public class GalleryItem : BaseEntity
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public GalleryMediaType MediaType { get; set; }
    public string MediaUrl { get; set; } = default!;
    /// <summary>Second image of a before/after pair.</summary>
    public string? AfterMediaUrl { get; set; }
    public Guid? ServiceId { get; set; }
    public SalonService? Service { get; set; }
    public int DisplayOrder { get; set; }
}
