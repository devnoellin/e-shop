using EShop.Domain.Common;

namespace EShop.Domain.Catalog;

public sealed class ProductVariant : Entity
{
    private ProductVariant() { }

    private ProductVariant(Guid productId, string sku, string labelZh, string labelEn, string colorHex, decimal price, int stockQuantity)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        Sku = sku;
        LabelZh = labelZh;
        LabelEn = labelEn;
        ColorHex = colorHex;
        Price = price;
        StockQuantity = stockQuantity;
        Version = 1;
    }

    public Guid ProductId { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string LabelZh { get; private set; } = string.Empty;
    public string LabelEn { get; private set; } = string.Empty;
    public string ColorHex { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public int Version { get; private set; }

    public static ProductVariant Create(Guid productId, string sku, string labelZh, string labelEn, string colorHex, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(sku) || price <= 0 || stockQuantity < 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "SKU、售價或庫存設定無效", 400);
        }

        return new ProductVariant(productId, sku.Trim().ToUpperInvariant(), labelZh.Trim(), labelEn.Trim(), colorHex.Trim(), price, stockQuantity);
    }

    public void DeductStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "購買數量必須大於 0", 400);
        }

        if (StockQuantity < quantity)
        {
            throw new DomainException(ErrorCodes.InsufficientStock, $"規格 {LabelZh} 庫存不足（剩餘 {StockQuantity} 件）", 409);
        }

        StockQuantity -= quantity;
        Version++;
    }

    public void RestoreStock(int quantity)
    {
        if (quantity <= 0)
        {
            return;
        }

        StockQuantity += quantity;
        Version++;
    }

    public void AdjustStock(int newStock)
    {
        if (newStock < 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "庫存不可小於 0", 400);
        }

        StockQuantity = newStock;
        Version++;
    }
}
