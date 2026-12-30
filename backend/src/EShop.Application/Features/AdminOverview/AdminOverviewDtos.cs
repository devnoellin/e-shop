using EShop.Application.Features.Orders;

namespace EShop.Application.Features.AdminOverview;

public sealed record LowStockItemDto(Guid ProductId, Guid VariantId, string ProductNameZh, string VariantLabelZh, int StockQuantity);

public sealed record AdminOverviewDto(
    decimal TotalRevenue,
    int TotalOrders,
    int TotalMembers,
    int LowStockCount,
    IReadOnlyList<OrderDto> RecentOrders,
    IReadOnlyList<LowStockItemDto> LowStockItems);
