using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.AdminOverview;
using EShop.Domain.Accounts;
using EShop.Domain.Catalog;
using EShop.Domain.Orders;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class AdminOverviewRepository : IAdminOverviewRepository
{
    private readonly AppDbContext _dbContext;

    public AdminOverviewRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .AsSplitQuery()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UserAccount>> GetAllMembersAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.UserAccounts
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.Products
            .AsNoTracking()
            .Include(p => p.Variants)
            .AsSplitQuery()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
}
