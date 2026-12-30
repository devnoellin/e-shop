using System.ComponentModel.DataAnnotations;
using EShop.Domain.Orders;

namespace EShop.Application.Features.Orders;

public sealed record CreateOrderRequest(
    [Required(ErrorMessage = "收件人姓名為必填"), StringLength(60, MinimumLength = 1)] string RecipientName,
    [Required(ErrorMessage = "收件人電話為必填"), StringLength(32, MinimumLength = 1)] string RecipientPhone,
    [Required(ErrorMessage = "縣市為必填"), StringLength(40, MinimumLength = 1)] string City,
    [Required(ErrorMessage = "郵遞區號為必填"), StringLength(16, MinimumLength = 1)] string PostalCode,
    [Required(ErrorMessage = "收件地址為必填"), StringLength(240, MinimumLength = 1)] string AddressLine,
    [StringLength(40)] string PaymentMethod,
    [StringLength(40)] string? CouponCode,
    [StringLength(500)] string? Note,
    [StringLength(40)] string? InvoiceType = null,
    [StringLength(32)] string? InvoiceCarrier = null,
    [StringLength(16)] string? CompanyTaxId = null,
    [StringLength(120)] string? CompanyTitle = null,
    [StringLength(16)] string? DonationCode = null);

public sealed record RequestReturnInput(
    [Required(ErrorMessage = "退貨原因為必填"), StringLength(120, MinimumLength = 1)] string Reason,
    [StringLength(500)] string? Note);

public sealed record OrderItemDto(
    Guid ProductId,
    Guid VariantId,
    string ProductNameZh,
    string ProductNameEn,
    string VariantLabelZh,
    string ImageUrl,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public sealed record OrderDto(
    Guid Id,
    string OrderNumber,
    string Status,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal ShippingFee,
    decimal GrandTotal,
    string? AppliedCouponCode,
    string RecipientName,
    string RecipientPhone,
    string ShippingAddressText,
    string PaymentMethod,
    string Note,
    string InvoiceType,
    string? InvoiceCarrier,
    string? CompanyTaxId,
    string? CompanyTitle,
    string? DonationCode,
    string? ReturnReason,
    string? ReturnNote,
    DateTimeOffset? ReturnRequestedAt,
    DateTimeOffset? RefundedAt,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItemDto> Items);

public static class OrderMapper
{
    public static OrderDto ToDto(Order order) =>
        new(
            order.Id,
            order.OrderNumber,
            order.Status.ToString(),
            order.Subtotal,
            order.DiscountAmount,
            order.ShippingFee,
            order.GrandTotal,
            order.AppliedCouponCode,
            order.RecipientName,
            order.RecipientPhone,
            order.ShippingAddressText,
            order.PaymentMethod,
            order.Note,
            order.InvoiceType.ToString(),
            order.InvoiceCarrier,
            order.CompanyTaxId,
            order.CompanyTitle,
            order.DonationCode,
            order.ReturnReason,
            order.ReturnNote,
            order.ReturnRequestedAt,
            order.RefundedAt,
            order.CreatedAt,
            order.Items.Select(i => new OrderItemDto(
                i.ProductId,
                i.VariantId,
                i.ProductNameZh,
                i.ProductNameEn,
                i.VariantLabelZh,
                i.ImageUrl,
                i.UnitPrice,
                i.Quantity,
                i.LineTotal)).ToList());
}
