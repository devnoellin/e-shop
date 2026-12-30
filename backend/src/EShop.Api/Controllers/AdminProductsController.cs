using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using EShop.Application.Common;
using EShop.Application.Features.AdminProducts;
using EShop.Application.Features.Catalog;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminProductsController : ControllerBase
{
    private readonly AdminProductsService _adminProductsService;
    private readonly IOutputCacheStore _outputCacheStore;

    public AdminProductsController(
        AdminProductsService adminProductsService,
        IOutputCacheStore outputCacheStore)
    {
        _adminProductsService = adminProductsService;
        _outputCacheStore = outputCacheStore;
    }

    [HttpGet("products")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductSummaryDto>>>> GetProducts(CancellationToken cancellationToken)
    {
        IReadOnlyList<ProductSummaryDto> products = await _adminProductsService.GetProductsAsync(cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<ProductSummaryDto>>.Ok(products, HttpContext.TraceIdentifier));
    }

    [HttpPost("products")]
    public async Task<ActionResult<ApiResponse<ProductSummaryDto>>> CreateProduct(
        [FromBody] AdminCreateProductRequest request,
        CancellationToken cancellationToken)
    {
        ProductSummaryDto created = await _adminProductsService.CreateProductAsync(request, cancellationToken);

        await _outputCacheStore.EvictByTagAsync("catalog", cancellationToken);
        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<ProductSummaryDto>.Ok(created, HttpContext.TraceIdentifier));
    }

    [HttpPut("products/{id:guid}")]
    public async Task<ActionResult<ApiResponse<ProductSummaryDto>>> UpdateProduct(
        Guid id,
        [FromBody] AdminUpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        ProductSummaryDto updated = await _adminProductsService.UpdateProductAsync(id, request, cancellationToken);

        await _outputCacheStore.EvictByTagAsync("catalog", cancellationToken);
        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<ProductSummaryDto>.Ok(updated, HttpContext.TraceIdentifier));
    }

    [HttpPut("variants/{variantId:guid}/stock")]
    public async Task<ActionResult<ApiResponse<ProductVariantDto>>> AdjustStock(
        Guid variantId,
        [FromBody] AdminAdjustStockRequest request,
        CancellationToken cancellationToken)
    {
        ProductVariantDto updated = await _adminProductsService.AdjustStockAsync(variantId, request, cancellationToken);

        await _outputCacheStore.EvictByTagAsync("catalog", cancellationToken);
        await _outputCacheStore.EvictByTagAsync("storefront", cancellationToken);

        return Ok(ApiResponse<ProductVariantDto>.Ok(updated, HttpContext.TraceIdentifier));
    }
}
