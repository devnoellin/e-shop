using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using EShop.Application.Common;
using EShop.Application.Features.AdminContent;
using EShop.Application.Features.Storefront;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminContentController : ControllerBase
{
    private readonly AdminContentService _adminContentService;
    private readonly IOutputCacheStore _outputCacheStore;

    public AdminContentController(
        AdminContentService adminContentService,
        IOutputCacheStore outputCacheStore)
    {
        _adminContentService = adminContentService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpGet("content")]
    public async Task<ActionResult<ApiResponse<AdminContentBundleDto>>> GetContent(CancellationToken cancellationToken)
    {
        AdminContentBundleDto bundle = await _adminContentService.GetContentAsync(cancellationToken);

        return Ok(ApiResponse<AdminContentBundleDto>.Ok(bundle, HttpContext.TraceIdentifier));
    }

    [HttpPost("marquees")]
    public async Task<ActionResult<ApiResponse<MarqueeDto>>> CreateMarquee(
        [FromBody] AdminUpsertMarqueeRequest request,
        CancellationToken cancellationToken)
    {
        MarqueeDto created = await _adminContentService.CreateMarqueeAsync(request, cancellationToken);

        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<MarqueeDto>.Ok(created, HttpContext.TraceIdentifier));
    }

    [HttpPut("marquees/{id:guid}")]
    public async Task<ActionResult<ApiResponse<MarqueeDto>>> UpdateMarquee(
        Guid id,
        [FromBody] AdminUpsertMarqueeRequest request,
        CancellationToken cancellationToken)
    {
        MarqueeDto updated = await _adminContentService.UpdateMarqueeAsync(id, request, cancellationToken);

        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<MarqueeDto>.Ok(updated, HttpContext.TraceIdentifier));
    }

    [HttpDelete("marquees/{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteMarquee(Guid id, CancellationToken cancellationToken)
    {
        await _adminContentService.DeleteMarqueeAsync(id, cancellationToken);
        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<bool>.Ok(true, HttpContext.TraceIdentifier));
    }

    [HttpPost("banners")]
    public async Task<ActionResult<ApiResponse<HeroBannerDto>>> CreateBanner(
        [FromBody] AdminUpsertBannerRequest request,
        CancellationToken cancellationToken)
    {
        HeroBannerDto created = await _adminContentService.CreateBannerAsync(request, cancellationToken);

        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<HeroBannerDto>.Ok(created, HttpContext.TraceIdentifier));
    }

    [HttpPut("banners/{id:guid}")]
    public async Task<ActionResult<ApiResponse<HeroBannerDto>>> UpdateBanner(
        Guid id,
        [FromBody] AdminUpsertBannerRequest request,
        CancellationToken cancellationToken)
    {
        HeroBannerDto updated = await _adminContentService.UpdateBannerAsync(id, request, cancellationToken);

        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<HeroBannerDto>.Ok(updated, HttpContext.TraceIdentifier));
    }

    [HttpDelete("banners/{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteBanner(Guid id, CancellationToken cancellationToken)
    {
        await _adminContentService.DeleteBannerAsync(id, cancellationToken);
        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<bool>.Ok(true, HttpContext.TraceIdentifier));
    }
}
