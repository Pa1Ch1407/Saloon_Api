using Saloon.Domain.Common;
using Saloon.Domain.Enums;

namespace Saloon.Domain.Entities;

public class Coupon : BaseEntity
{
    public Guid? PromotionId { get; set; }
    public Promotion? Promotion { get; set; }

    public string Code { get; set; } = default!;
    public DiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public decimal MinOrderAmount { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public int? UsageLimit { get; set; }
    public int TimesUsed { get; set; }

    public bool IsRedeemable(DateTime now, decimal amount)
        => IsActive
           && now >= ValidFrom && now <= ValidTo
           && amount >= MinOrderAmount
           && (UsageLimit is null || TimesUsed < UsageLimit);

    public decimal CalculateDiscount(decimal amount)
    {
        var discount = DiscountType == DiscountType.Percentage
            ? amount * DiscountValue / 100m
            : DiscountValue;

        if (MaxDiscountAmount is { } cap && discount > cap) discount = cap;
        return Math.Round(Math.Min(discount, amount), 2);
    }
}
