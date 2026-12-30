using System.ComponentModel.DataAnnotations;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Promotions;

public sealed record CouponDto(
    Guid Id,
    string Code,
    string TitleZh,
    string TitleEn,
    string DescriptionZh,
    string DescriptionEn,
    string DiscountType,
    decimal DiscountValue,
    decimal MinOrderAmount,
    decimal? MaxDiscountAmount,
    int TotalLimit,
    int ClaimedCount,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    bool IsActive,
    bool IsClaimed);

public sealed record MemberCouponDto(
    Guid MemberCouponId,
    string Code,
    string TitleZh,
    string TitleEn,
    string DescriptionZh,
    string DescriptionEn,
    string DiscountType,
    decimal DiscountValue,
    decimal MinOrderAmount,
    decimal? MaxDiscountAmount,
    DateTimeOffset EndsAt,
    bool IsUsed,
    bool IsExpired,
    string? OrderNumber);

public sealed record CouponPreviewRequest(
    [Required(ErrorMessage = "優惠碼為必填"), StringLength(40, MinimumLength = 1)] string CouponCode);

public sealed record CouponPreviewDto(
    string CouponCode,
    string TitleZh,
    string TitleEn,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal ShippingFee,
    decimal GrandTotal);

public static class PromotionMapper
{
    public static CouponDto ToDto(Coupon coupon, bool isClaimed) =>
        new(
            coupon.Id,
            coupon.Code,
            coupon.TitleZh,
            coupon.TitleEn,
            coupon.DescriptionZh,
            coupon.DescriptionEn,
            coupon.DiscountType.ToString(),
            coupon.DiscountValue,
            coupon.MinOrderAmount,
            coupon.MaxDiscountAmount,
            coupon.TotalLimit,
            coupon.ClaimedCount,
            coupon.StartsAt,
            coupon.EndsAt,
            coupon.IsActive,
            isClaimed);
}
