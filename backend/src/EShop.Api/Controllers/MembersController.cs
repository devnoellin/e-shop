using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EShop.Api.Extensions;
using EShop.Application.Common;
using EShop.Application.Features.Auth;
using EShop.Application.Features.Catalog;
using EShop.Application.Features.Members;
using EShop.Application.Features.Promotions;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/members")]
[Authorize]
public sealed class MembersController : ControllerBase
{
    private readonly MemberService _memberService;

    public MembersController(MemberService memberService) => _memberService = memberService;

    [HttpPut("profile")]
    public async Task<ActionResult<ApiResponse<AuthUserDto>>> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        AuthUserDto result = await _memberService.UpdateProfileAsync(User.GetRequiredUserId(), request, cancellationToken);

        return Ok(ApiResponse<AuthUserDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPost("password")]
    public async Task<ActionResult<ApiResponse<bool>>> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        await _memberService.ChangePasswordAsync(User.GetRequiredUserId(), request, cancellationToken);

        return Ok(ApiResponse<bool>.Ok(true, HttpContext.TraceIdentifier));
    }

    [HttpGet("addresses")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ShippingAddressDto>>>> GetAddresses(CancellationToken cancellationToken)
    {
        IReadOnlyList<ShippingAddressDto> result = await _memberService.GetAddressesAsync(User.GetRequiredUserId(), cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<ShippingAddressDto>>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPost("addresses")]
    public async Task<ActionResult<ApiResponse<ShippingAddressDto>>> AddAddress([FromBody] CreateAddressRequest request, CancellationToken cancellationToken)
    {
        ShippingAddressDto result = await _memberService.AddAddressAsync(User.GetRequiredUserId(), request, cancellationToken);

        return Ok(ApiResponse<ShippingAddressDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpDelete("addresses/{addressId:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteAddress(Guid addressId, CancellationToken cancellationToken)
    {
        await _memberService.DeleteAddressAsync(User.GetRequiredUserId(), addressId, cancellationToken);

        return Ok(ApiResponse<bool>.Ok(true, HttpContext.TraceIdentifier));
    }

    [HttpGet("coupons")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MemberCouponDto>>>> GetCoupons(CancellationToken cancellationToken)
    {
        IReadOnlyList<MemberCouponDto> result = await _memberService.GetCouponsAsync(User.GetRequiredUserId(), cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<MemberCouponDto>>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpGet("wishlist")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductSummaryDto>>>> GetWishlist(CancellationToken cancellationToken)
    {
        IReadOnlyList<ProductSummaryDto> result = await _memberService.GetWishlistAsync(User.GetRequiredUserId(), cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<ProductSummaryDto>>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPost("wishlist/{productId:guid}/toggle")]
    public async Task<ActionResult<ApiResponse<WishlistToggleDto>>> ToggleWishlist(Guid productId, CancellationToken cancellationToken)
    {
        WishlistToggleDto result = await _memberService.ToggleWishlistAsync(User.GetRequiredUserId(), productId, cancellationToken);

        return Ok(ApiResponse<WishlistToggleDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}
