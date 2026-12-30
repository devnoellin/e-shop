using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.Catalog;
using EShop.Domain.Catalog;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class CatalogRepository : ICatalogRepository
{
    private readonly AppDbContext _dbContext;

    public CatalogRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.Categories.AsNoTracking().OrderBy(c => c.SortOrder).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> QueryPublishedProductsAsync(ProductListQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Product> q = _dbContext.Products.AsNoTracking()
            .Include(p => p.Variants)
            .AsSplitQuery()
            .Where(p => p.IsPublished);

        if (!string.IsNullOrWhiteSpace(query.Category) && !string.Equals(query.Category, "all", StringComparison.OrdinalIgnoreCase))
        {
            string category = query.Category.Trim().ToLowerInvariant();

            q = q.Where(p => p.CategorySlug == category);
        }

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            string pattern = $"%{query.Keyword.Trim()}%";

            q = q.Where(p =>
                EF.Functions.ILike(p.NameZh, pattern)
                || EF.Functions.ILike(p.NameEn, pattern)
                || EF.Functions.ILike(p.SubtitleZh, pattern)
                || EF.Functions.ILike(p.MaterialZh, pattern));
        }

        if (query.MinPrice.HasValue)
        {
            q = q.Where(p => p.BasePrice >= query.MinPrice.Value);
        }
        if (query.MaxPrice.HasValue)
        {
            q = q.Where(p => p.BasePrice <= query.MaxPrice.Value);
        }

        q = query.Sort switch
        {
            "price_asc" => q.OrderBy(p => p.BasePrice),
            "price_desc" => q.OrderByDescending(p => p.BasePrice),
            "popular" => q.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.CreatedAt),
            _ => q.OrderByDescending(p => p.CreatedAt)
        };

        return await q.ToListAsync(cancellationToken);
    }

    public Task<Product?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        _dbContext.Products.AsNoTracking()
            .Include(p => p.Variants)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Slug == slug, cancellationToken);

    public async Task<IReadOnlyList<Product>> GetRelatedProductsAsync(string categorySlug, Guid excludeProductId, CancellationToken cancellationToken = default) =>
        await _dbContext.Products.AsNoTracking()
            .Include(p => p.Variants)
            .AsSplitQuery()
            .Where(p => p.IsPublished && p.Id != excludeProductId)
            .OrderByDescending(p => p.CategorySlug == categorySlug)
            .ThenByDescending(p => p.IsFeatured)
            .Take(4)
            .ToListAsync(cancellationToken);
}
