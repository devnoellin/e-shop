using EShop.Domain.Accounts;
using EShop.Domain.Catalog;
using EShop.Domain.Orders;

namespace EShop.Application.Features.AdminOverview;

public interface IAdminOverviewRepository
{
    Task<IReadOnlyList<Order>> GetAllOrdersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserAccount>> GetAllMembersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default);
}
