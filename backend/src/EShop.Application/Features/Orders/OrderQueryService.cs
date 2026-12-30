using EShop.Domain.Common;
using EShop.Domain.Orders;

namespace EShop.Application.Features.Orders;

public sealed class OrderQueryService
{
    private readonly IOrderRepository _orderRepository;

    public OrderQueryService(IOrderRepository orderRepository) => _orderRepository = orderRepository;

    public async Task<IReadOnlyList<OrderDto>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Order> orders = await _orderRepository.GetUserOrdersAsync(userId, cancellationToken);

        return orders.Select(OrderMapper.ToDto).ToList();
    }

    public async Task<OrderDto> GetByOrderNumberAsync(Guid userId, string orderNumber, CancellationToken cancellationToken = default)
    {
        Order order = await _orderRepository.FindByOrderNumberAsync(orderNumber, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到此訂單", 404);

        if (order.UserId != userId)
        {
            throw new DomainException(ErrorCodes.Forbidden, "無權檢視此訂單", 403);
        }

        return OrderMapper.ToDto(order);
    }
}
