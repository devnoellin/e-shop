using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EShop.Application.Common;
using EShop.Application.Features.AdminOrders;
using EShop.Application.Features.Orders;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminOrdersController : ControllerBase
{
    private readonly AdminOrdersService _adminOrdersService;
    private readonly CheckoutCoordinator _checkoutCoordinator;

    public AdminOrdersController(
        AdminOrdersService adminOrdersService,
        CheckoutCoordinator checkoutCoordinator)
    {
        _adminOrdersService = adminOrdersService;
        _checkoutCoordinator = checkoutCoordinator;
    }

    [HttpGet("orders")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<OrderDto>>>> GetOrders(CancellationToken cancellationToken)
    {
        IReadOnlyList<OrderDto> orders = await _adminOrdersService.GetOrdersAsync(cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<OrderDto>>.Ok(orders, HttpContext.TraceIdentifier));
    }

    [HttpPut("orders/{orderNumber}/status")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> UpdateOrderStatus(
        string orderNumber,
        [FromBody] AdminUpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        OrderDto updated = await _adminOrdersService.UpdateOrderStatusAsync(orderNumber, request, cancellationToken);

        return Ok(ApiResponse<OrderDto>.Ok(updated, HttpContext.TraceIdentifier));
    }

    [HttpPost("orders/{orderNumber}/return/approve")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> ApproveReturn(string orderNumber, CancellationToken cancellationToken)
    {
        OrderDto updated = await _checkoutCoordinator.ApproveReturnAsync(orderNumber, cancellationToken);

        return Ok(ApiResponse<OrderDto>.Ok(updated, HttpContext.TraceIdentifier));
    }

    [HttpPost("orders/{orderNumber}/return/reject")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> RejectReturn(string orderNumber, CancellationToken cancellationToken)
    {
        OrderDto updated = await _checkoutCoordinator.RejectReturnAsync(orderNumber, cancellationToken);

        return Ok(ApiResponse<OrderDto>.Ok(updated, HttpContext.TraceIdentifier));
    }
}
