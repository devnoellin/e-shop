using System.ComponentModel.DataAnnotations;

namespace EShop.Application.Features.AdminPromotions;

public sealed record AdminCreateCouponRequest(
    [Required, StringLength(40)] string Code,
    [Required, StringLength(120)] string TitleZh,
    [Required, StringLength(120)] string TitleEn,
    [Required, StringLength(300)] string DescriptionZh,
    [Required, StringLength(300)] string DescriptionEn,
    [Required, StringLength(24)] string DiscountType,
    [Range(typeof(decimal), "0", "9999999")] decimal DiscountValue,
    [Range(typeof(decimal), "0", "9999999")] decimal MinOrderAmount,
    [Range(typeof(decimal), "0", "9999999")] decimal? MaxDiscountAmount,
    [Range(1, 1000000)] int TotalLimit,
    [Range(1, 3650)] int ValidDays);

public sealed record AdminUpdateCouponRequest(
    [Required, StringLength(120)] string TitleZh,
    [Required, StringLength(120)] string TitleEn,
    bool IsActive,
    [Range(1, 1000000)] int TotalLimit);
