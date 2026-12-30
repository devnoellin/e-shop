using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EShop.Api.Extensions;
using EShop.Application.Common;
using EShop.Application.Features.Carts;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/cart")]
[Authorize]
public sealed class CartController : ControllerBase
{
    private readonly CartService _cartService;

    public CartController(CartService cartService) => _cartService = cartService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<CartSummaryDto>>> GetCart(CancellationToken cancellationToken)
    {
        CartSummaryDto result = await _cartService.GetCartAsync(User.GetRequiredUserId(), cancellationToken);

        return Ok(ApiResponse<CartSummaryDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPost("items")]
    public async Task<ActionResult<ApiResponse<CartSummaryDto>>> AddItem([FromBody] AddCartItemRequest request, CancellationToken cancellationToken)
    {
        CartSummaryDto result = await _cartService.AddItemAsync(User.GetRequiredUserId(), request, cancellationToken);

        return Ok(ApiResponse<CartSummaryDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPut("items/{variantId:guid}")]
    public async Task<ActionResult<ApiResponse<CartSummaryDto>>> UpdateItem(Guid variantId, [FromBody] UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        CartSummaryDto result = await _cartService.UpdateItemAsync(User.GetRequiredUserId(), variantId, request, cancellationToken);

        return Ok(ApiResponse<CartSummaryDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpDelete("items/{variantId:guid}")]
    public async Task<ActionResult<ApiResponse<CartSummaryDto>>> RemoveItem(Guid variantId, CancellationToken cancellationToken)
    {
        CartSummaryDto result = await _cartService.RemoveItemAsync(User.GetRequiredUserId(), variantId, cancellationToken);

        return Ok(ApiResponse<CartSummaryDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    [HttpPost("merge")]
    public async Task<ActionResult<ApiResponse<CartSummaryDto>>> MergeItems([FromBody] MergeCartRequest request, CancellationToken cancellationToken)
    {
        CartSummaryDto result = await _cartService.MergeItemsAsync(User.GetRequiredUserId(), request, cancellationToken);

        return Ok(ApiResponse<CartSummaryDto>.Ok(result, HttpContext.TraceIdentifier));
    }
}
