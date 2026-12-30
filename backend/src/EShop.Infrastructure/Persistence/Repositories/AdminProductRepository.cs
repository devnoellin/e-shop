using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.AdminProducts;
using EShop.Domain.Catalog;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class AdminProductRepository : IAdminProductRepository
{
    private readonly AppDbContext _dbContext;

    public AdminProductRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.Products
            .AsNoTracking()
            .Include(p => p.Variants)
            .AsSplitQuery()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<Product?> FindProductAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.Products
            .Include(p => p.Variants)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<ProductVariant?> FindVariantAsync(Guid variantId, CancellationToken cancellationToken = default) =>
        _dbContext.ProductVariants.FirstOrDefaultAsync(v => v.Id == variantId, cancellationToken);

    public async Task AddProductAsync(Product product, CancellationToken cancellationToken = default) =>
        await _dbContext.Products.AddAsync(product, cancellationToken);
}
