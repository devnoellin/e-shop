using EShop.Application.Features.Orders;
using EShop.Domain.Accounts;
using EShop.Domain.Catalog;
using EShop.Domain.Orders;

namespace EShop.Application.Features.AdminOverview;

public sealed class AdminOverviewService
{
    private const int LowStockThreshold = 10;
    private const int RecentOrdersLimit = 6;
    private readonly IAdminOverviewRepository _repository;

    public AdminOverviewService(IAdminOverviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<AdminOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Order> orders = await _repository.GetAllOrdersAsync(cancellationToken);
        IReadOnlyList<UserAccount> members = await _repository.GetAllMembersAsync(cancellationToken);
        IReadOnlyList<Product> products = await _repository.GetAllProductsAsync(cancellationToken);

        decimal revenue = orders
            .Where(o => o.Status is not (OrderStatus.Cancelled or OrderStatus.Refunded))
            .Sum(o => o.GrandTotal);
        List<LowStockItemDto> lowStocks = products
            .SelectMany(p => p.Variants
                .Where(v => v.StockQuantity <= LowStockThreshold)
                .Select(v => new LowStockItemDto(p.Id, v.Id, p.NameZh, v.LabelZh, v.StockQuantity)))
            .OrderBy(i => i.StockQuantity)
            .ToList();

        return new AdminOverviewDto(
            revenue,
            orders.Count,
            members.Count,
            lowStocks.Count,
            orders.Take(RecentOrdersLimit).Select(OrderMapper.ToDto).ToList(),
            lowStocks);
    }
}
