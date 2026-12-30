using System.ComponentModel.DataAnnotations;
using EShop.Application.Features.Catalog;
using EShop.Application.Features.Promotions;

namespace EShop.Application.Features.Members;

public sealed record UpdateProfileRequest(
    [Required(ErrorMessage = "會員名稱為必填"), StringLength(40, MinimumLength = 2, ErrorMessage = "會員名稱長度需介於 2 至 40 字元")] string DisplayName,
    [StringLength(32)] string Phone);

public sealed record ChangePasswordRequest(
    [Required(ErrorMessage = "目前密碼為必填"), StringLength(128, MinimumLength = 1)] string CurrentPassword,
    [Required(ErrorMessage = "新密碼為必填"), StringLength(128, MinimumLength = 8, ErrorMessage = "新密碼長度至少需要 8 個字元")] string NewPassword);

public sealed record CreateAddressRequest(
    [Required(ErrorMessage = "收件人姓名為必填"), StringLength(60, MinimumLength = 1)] string RecipientName,
    [Required(ErrorMessage = "聯絡電話為必填"), StringLength(32, MinimumLength = 1)] string Phone,
    [Required(ErrorMessage = "縣市為必填"), StringLength(40, MinimumLength = 1)] string City,
    [Required(ErrorMessage = "郵遞區號為必填"), StringLength(16, MinimumLength = 1)] string PostalCode,
    [Required(ErrorMessage = "詳細地址為必填"), StringLength(240, MinimumLength = 1)] string AddressLine,
    bool IsDefault);

public sealed record ShippingAddressDto(
    Guid Id,
    string RecipientName,
    string Phone,
    string City,
    string PostalCode,
    string AddressLine,
    bool IsDefault);

public sealed record WishlistToggleDto(Guid ProductId, bool IsWishlisted);

public sealed record MemberSummaryPayload(
    IReadOnlyList<ShippingAddressDto> Addresses,
    IReadOnlyList<MemberCouponDto> Coupons,
    IReadOnlyList<ProductSummaryDto> Wishlist);
