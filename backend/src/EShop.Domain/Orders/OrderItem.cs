using EShop.Domain.Common;

namespace EShop.Domain.Orders;

public sealed class OrderItem : Entity
{
    private OrderItem() { }

    private OrderItem(
        Guid orderId,
        Guid productId,
        Guid variantId,
        string productNameZh,
        string productNameEn,
        string variantLabelZh,
        string imageUrl,
        decimal unitPrice,
        int quantity)
    {
        Id = Guid.NewGuid();
        OrderId = orderId;
        ProductId = productId;
        VariantId = variantId;
        ProductNameZh = productNameZh;
        ProductNameEn = productNameEn;
        VariantLabelZh = variantLabelZh;
        ImageUrl = imageUrl;
        UnitPrice = unitPrice;
        Quantity = quantity;
        LineTotal = unitPrice * quantity;
    }

    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid VariantId { get; private set; }
    public string ProductNameZh { get; private set; } = string.Empty;
    public string ProductNameEn { get; private set; } = string.Empty;
    public string VariantLabelZh { get; private set; } = string.Empty;
    public string ImageUrl { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal { get; private set; }

    public static OrderItem Create(
        Guid orderId,
        Guid productId,
        Guid variantId,
        string productNameZh,
        string productNameEn,
        string variantLabelZh,
        string imageUrl,
        decimal unitPrice,
        int quantity) =>
        new(orderId, productId, variantId, productNameZh, productNameEn, variantLabelZh, imageUrl, unitPrice, quantity);
}
