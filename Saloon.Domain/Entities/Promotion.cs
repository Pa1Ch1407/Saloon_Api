using Saloon.Domain.Common;
using Saloon.Domain.Enums;

namespace Saloon.Domain.Entities;

public class Promotion : BaseEntity
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public string? BannerImageUrl { get; set; }
    public DiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public DateTime StartsOn { get; set; }
    public DateTime EndsOn { get; set; }
    /// <summary>Show on the public home page banner carousel.</summary>
    public bool ShowOnBanner { get; set; }
    public int DisplayOrder { get; set; }

    public ICollection<Coupon> Coupons { get; set; } = new List<Coupon>();

    public bool IsLive(DateTime now) => IsActive && now >= StartsOn && now <= EndsOn;
}
