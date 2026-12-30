using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.Carts;
using EShop.Domain.Carts;
using EShop.Domain.Catalog;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class CartRepository : ICartRepository
{
    private readonly AppDbContext _dbContext;

    public CartRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public async Task<IReadOnlyList<CartItem>> GetUserCartItemsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _dbContext.CartItems
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);

    public Task<CartItem?> FindCartItemAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default) =>
        _dbContext.CartItems.FirstOrDefaultAsync(c => c.UserId == userId && c.VariantId == variantId, cancellationToken);

    public async Task<(Product Product, ProductVariant Variant)?> FindProductVariantAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        ProductVariant? variant = await _dbContext.ProductVariants.AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == variantId, cancellationToken);

        if (variant is null)
        {
            return null;
        }

        Product? product = await _dbContext.Products.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == variant.ProductId && p.IsPublished, cancellationToken);

        return product is null ? null : (product, variant);
    }

    public async Task<Dictionary<Guid, (Product Product, ProductVariant Variant)>> GetVariantsMapAsync(IEnumerable<Guid> variantIds, CancellationToken cancellationToken = default)
    {
        List<Guid> ids = variantIds.Distinct().ToList();
        List<ProductVariant> variants = await _dbContext.ProductVariants.AsNoTracking()
            .Where(v => ids.Contains(v.Id))
            .ToListAsync(cancellationToken);

        List<Guid> productIds = variants.Select(v => v.ProductId).Distinct().ToList();
        Dictionary<Guid, Product> products = await _dbContext.Products.AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        Dictionary<Guid, (Product, ProductVariant)> map = [];
        foreach (ProductVariant variant in variants)
        {
            if (products.TryGetValue(variant.ProductId, out Product? product))
            {
                map[variant.Id] = (product, variant);
            }
        }

        return map;
    }

    public async Task AddAsync(CartItem item, CancellationToken cancellationToken = default) =>
        await _dbContext.CartItems.AddAsync(item, cancellationToken);

    public void Remove(CartItem item) => _dbContext.CartItems.Remove(item);

    public void RemoveRange(IEnumerable<CartItem> items) => _dbContext.CartItems.RemoveRange(items);
}
