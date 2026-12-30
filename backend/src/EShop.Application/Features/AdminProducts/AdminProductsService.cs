using EShop.Application.Features.Catalog;
using EShop.Application.Ports;
using EShop.Domain.Catalog;
using EShop.Domain.Common;

namespace EShop.Application.Features.AdminProducts;

public sealed class AdminProductsService
{
    private readonly IAdminProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public AdminProductsService(
        IAdminProductRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<ProductSummaryDto>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> products = await _repository.GetAllProductsAsync(cancellationToken);

        return products.Select(CatalogMapper.ToSummary).ToList();
    }

    public async Task<ProductSummaryDto> CreateProductAsync(
        AdminCreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        Product product = Product.Create(
            request.Slug,
            request.NameZh,
            request.NameEn,
            request.SubtitleZh,
            request.SubtitleEn,
            request.SubtitleZh,
            request.SubtitleEn,
            "天然材質製作",
            "Crafted with natural materials",
            request.CategorySlug,
            request.BasePrice,
            request.ImageUrl,
            true,
            true,
            _timeProvider.GetUtcNow());

        product.AddVariant(request.Sku, request.VariantLabelZh, request.VariantLabelEn, "#E8E3D9", request.BasePrice, request.InitialStock);
        await _repository.AddProductAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CatalogMapper.ToSummary(product);
    }

    public async Task<ProductSummaryDto> UpdateProductAsync(
        Guid id,
        AdminUpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        Product product = await _repository.FindProductAsync(id, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到指定商品", 404);

        product.UpdateCatalogInfo(request.NameZh, request.NameEn, request.BasePrice, request.IsPublished, request.IsFeatured);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CatalogMapper.ToSummary(product);
    }

    public async Task<ProductVariantDto> AdjustStockAsync(
        Guid variantId,
        AdminAdjustStockRequest request,
        CancellationToken cancellationToken = default)
    {
        ProductVariant variant = await _repository.FindVariantAsync(variantId, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到指定商品規格", 404);

        variant.AdjustStock(request.StockQuantity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CatalogMapper.ToVariant(variant);
    }
}
