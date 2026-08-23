using Saloon.Domain.Common;

namespace Saloon.Domain.Entities;

/// <summary>Single-row table backing the public About Us / Contact Us content and business hours.</summary>
public class SalonProfile : BaseEntity
{
    public string Name { get; set; } = "Saloon - Beauty Saloon";
    public string? Story { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? Pincode { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactMobile { get; set; }
    public string? MapEmbedUrl { get; set; }
    public TimeOnly OpeningTime { get; set; } = new(9, 0);
    public TimeOnly ClosingTime { get; set; } = new(20, 0);
}
