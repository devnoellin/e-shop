using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using EShop.Api.Extensions;
using EShop.Application.Common;
using EShop.Application.Features.Orders;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
[Authorize]
public sealed class OrdersController : ControllerBase
{
    private readonly CheckoutCoordinator _checkoutCoordinator;
    private readonly OrderQueryService _orderQueryService;

    public OrdersController(CheckoutCoordinator checkoutCoordinator, OrderQueryService orderQueryService)
    {
        _checkoutCoordinator = checkoutCoordinator;
        _orderQueryService = orderQueryService;
    }

    [HttpPost]
    [EnableRateLimiting("checkout")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> PlaceOrder(
        [FromBody] CreateOrderRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        OrderDto result = await _checkoutCoordinator.PlaceOrderAsync(User.GetRequiredUserId(), idempotencyKey ?? string.Empty, request, cancellationToken);

        return Ok(ApiResponse<OrderDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<OrderDto>>>> GetMyOrders(CancellationToken cancellationToken)
    {
        IReadOnlyList<OrderDto> result = await _orderQueryService.GetUserOrdersAsync(User.GetRequiredUserId(), cancellationToken);

        return Ok(ApiResponse<IReadOnlyList<OrderDto>>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpGet("{orderNumber}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetOrderDetail(string orderNumber, CancellationToken cancellationToken)
    {
        OrderDto result = await _orderQueryService.GetByOrderNumberAsync(User.GetRequiredUserId(), orderNumber, cancellationToken);

        return Ok(ApiResponse<OrderDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPost("{orderNumber}/cancel")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> CancelOrder(string orderNumber, CancellationToken cancellationToken)
    {
        OrderDto result = await _checkoutCoordinator.CancelOrderAsync(User.GetRequiredUserId(), orderNumber, cancellationToken);

        return Ok(ApiResponse<OrderDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPost("{orderNumber}/return")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> RequestReturn(
        string orderNumber,
        [FromBody] RequestReturnInput request,
        CancellationToken cancellationToken)
    {
        OrderDto result = await _checkoutCoordinator.RequestReturnAsync(User.GetRequiredUserId(), orderNumber, request, cancellationToken);

        return Ok(ApiResponse<OrderDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}
