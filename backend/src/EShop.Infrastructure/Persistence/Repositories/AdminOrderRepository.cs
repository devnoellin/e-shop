using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.AdminOrders;
using EShop.Domain.Orders;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class AdminOrderRepository : IAdminOrderRepository
{
    private readonly AppDbContext _dbContext;

    public AdminOrderRepository(AppDbContext dbContext)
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

    public Task<Order?> FindOrderByNumberAsync(string orderNumber, CancellationToken cancellationToken = default) =>
        _dbContext.Orders
            .Include(o => o.Items)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber, cancellationToken);
}
