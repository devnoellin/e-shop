using EShop.Application.Features.Orders;
using EShop.Application.Ports;
using EShop.Domain.Common;
using EShop.Domain.Orders;

namespace EShop.Application.Features.AdminOrders;

public sealed class AdminOrdersService
{
    private readonly IAdminOrderRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public AdminOrdersService(
        IAdminOrderRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Order> orders = await _repository.GetAllOrdersAsync(cancellationToken);

        return orders.Select(OrderMapper.ToDto).ToList();
    }

    public async Task<OrderDto> UpdateOrderStatusAsync(
        string orderNumber,
        AdminUpdateOrderStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        Order order = await _repository.FindOrderByNumberAsync(orderNumber, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到指定訂單", 404);

        if (!Enum.TryParse<OrderStatus>(request.Status, true, out OrderStatus nextStatus))
        {
            throw new DomainException(ErrorCodes.ValidationError, "無效的訂單狀態", 400);
        }

        order.SetStatus(nextStatus, _timeProvider.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OrderMapper.ToDto(order);
    }
}
