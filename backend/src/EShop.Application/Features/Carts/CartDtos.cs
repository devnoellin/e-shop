using System.ComponentModel.DataAnnotations;

namespace EShop.Application.Features.Carts;

public sealed record AddCartItemRequest(
    Guid ProductId,
    Guid VariantId,
    [Range(1, 999, ErrorMessage = "購買數量需介於 1 至 999 之間")] int Quantity);

public sealed record UpdateCartItemRequest(
    [Range(0, 999, ErrorMessage = "購買數量需介於 0 至 999 之間")] int Quantity);

public sealed record MergeCartRequest(
    [Required] IReadOnlyList<AddCartItemRequest> Items);

public sealed record CartItemDto(
    Guid ProductId,
    Guid VariantId,
    string Slug,
    string ProductNameZh,
    string ProductNameEn,
    string VariantLabelZh,
    string VariantLabelEn,
    string ImageUrl,
    decimal UnitPrice,
    int Quantity,
    int AvailableStock,
    decimal LineTotal);

public sealed record CartSummaryDto(
    IReadOnlyList<CartItemDto> Items,
    int TotalQuantity,
    decimal Subtotal,
    decimal EstimatedShippingFee,
    decimal FreeShippingThreshold);
