using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using EShop.Application.Common;
using EShop.Application.Features.Catalog;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/products")]
[AllowAnonymous]
public sealed class ProductsController : ControllerBase
{
    private readonly CatalogService _catalogService;

    public ProductsController(CatalogService catalogService) => _catalogService = catalogService;

    [HttpGet("categories")]
    [OutputCache(PolicyName = "PublicCatalog")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryDto>>>> GetCategories(CancellationToken cancellationToken)
    {
        IReadOnlyList<CategoryDto> result = await _catalogService.GetCategoriesAsync(cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<CategoryDto>>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpGet]
    [OutputCache(PolicyName = "PublicCatalog")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductSummaryDto>>>> QueryProducts(
        [FromQuery] string? category,
        [FromQuery] string? keyword,
        [FromQuery] string? sort,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        CancellationToken cancellationToken)
    {
        ProductListQuery query = new(category, keyword, sort, minPrice, maxPrice);
        IReadOnlyList<ProductSummaryDto> result = await _catalogService.QueryProductsAsync(query, cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<ProductSummaryDto>>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpGet("{slug}")]
    [OutputCache(PolicyName = "PublicCatalog")]
    public async Task<ActionResult<ApiResponse<ProductDetailDto>>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        ProductDetailDto result = await _catalogService.GetBySlugAsync(slug, cancellationToken);

        return Ok(ApiResponse<ProductDetailDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}
