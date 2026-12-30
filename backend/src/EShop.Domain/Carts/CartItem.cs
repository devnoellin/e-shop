using EShop.Domain.Common;

namespace EShop.Domain.Carts;

public sealed class CartItem : AggregateRoot
{
    private CartItem() { }

    private CartItem(Guid userId, Guid productId, Guid variantId, int quantity, DateTimeOffset updatedAt)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        ProductId = productId;
        VariantId = variantId;
        Quantity = quantity;
        UpdatedAt = updatedAt;
    }

    public Guid UserId { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid VariantId { get; private set; }
    public int Quantity { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static CartItem Create(Guid userId, Guid productId, Guid variantId, int quantity, DateTimeOffset? utcNow = null)
    {
        if (quantity <= 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "購物車數量需大於 0", 400);
        }

        return new CartItem(userId, productId, variantId, quantity, utcNow ?? DateTimeOffset.UtcNow);
    }

    public void SetQuantity(int quantity, DateTimeOffset? utcNow = null)
    {
        if (quantity <= 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "購物車數量需大於 0", 400);
        }

        Quantity = quantity;
        UpdatedAt = utcNow ?? DateTimeOffset.UtcNow;
    }

    public void AddQuantity(int delta, DateTimeOffset? utcNow = null)
    {
        if (delta <= 0)
        {
            return;
        }
        Quantity += delta;
        UpdatedAt = utcNow ?? DateTimeOffset.UtcNow;
    }
}
