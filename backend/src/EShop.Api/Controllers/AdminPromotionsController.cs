using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using EShop.Application.Common;
using EShop.Application.Features.AdminPromotions;
using EShop.Application.Features.Promotions;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminPromotionsController : ControllerBase
{
    private readonly AdminPromotionsService _adminPromotionsService;
    private readonly IOutputCacheStore _outputCacheStore;

    public AdminPromotionsController(
        AdminPromotionsService adminPromotionsService,
        IOutputCacheStore outputCacheStore)
    {
        _adminPromotionsService = adminPromotionsService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpGet("coupons")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CouponDto>>>> GetCoupons(CancellationToken cancellationToken)
    {
        IReadOnlyList<CouponDto> coupons = await _adminPromotionsService.GetCouponsAsync(cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<CouponDto>>.Ok(coupons, HttpContext.TraceIdentifier));
    }

    [HttpPost("coupons")]
    public async Task<ActionResult<ApiResponse<CouponDto>>> CreateCoupon(
        [FromBody] AdminCreateCouponRequest request,
        CancellationToken cancellationToken)
    {
        CouponDto created = await _adminPromotionsService.CreateCouponAsync(request, cancellationToken);

        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<CouponDto>.Ok(created, HttpContext.TraceIdentifier));
    }

    [HttpPut("coupons/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CouponDto>>> UpdateCoupon(
        Guid id,
        [FromBody] AdminUpdateCouponRequest request,
        CancellationToken cancellationToken)
    {
        CouponDto updated = await _adminPromotionsService.UpdateCouponAsync(id, request, cancellationToken);

        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<CouponDto>.Ok(updated, HttpContext.TraceIdentifier));
    }
}
