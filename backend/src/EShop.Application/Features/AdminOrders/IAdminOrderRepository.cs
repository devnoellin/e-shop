using EShop.Domain.Orders;

namespace EShop.Application.Features.AdminOrders;

public interface IAdminOrderRepository
{
    Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
    Task<Order?> FindOrderByNumberAsync(string orderNumber, CancellationToken cancellationToken = default);
}
