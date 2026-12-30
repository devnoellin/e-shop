using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EShop.Api.Extensions;
using EShop.Application.Common;
using EShop.Application.Features.Promotions;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/promotions")]
public sealed class PromotionsController : ControllerBase
{
    private readonly PromotionService _promotionService;

    public PromotionsController(PromotionService promotionService) => _promotionService = promotionService;

    [HttpGet("coupons")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CouponDto>>>> GetCoupons(CancellationToken cancellationToken)
    {
        IReadOnlyList<CouponDto> result = await _promotionService.GetPublicCouponsAsync(User.TryGetUserId(), cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<CouponDto>>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPost("coupons/{code}/claim")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<CouponDto>>> ClaimCoupon(string code, CancellationToken cancellationToken)
    {
        CouponDto result = await _promotionService.ClaimCouponAsync(User.GetRequiredUserId(), code, cancellationToken);

        return Ok(ApiResponse<CouponDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPost("preview")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<CouponPreviewDto>>> PreviewDiscount([FromBody] CouponPreviewRequest request, CancellationToken cancellationToken)
    {
        CouponPreviewDto result = await _promotionService.PreviewDiscountAsync(User.GetRequiredUserId(), request, cancellationToken);

        return Ok(ApiResponse<CouponPreviewDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}
