using EShop.Domain.Common;

namespace EShop.Domain.Accounts;

public sealed class WishlistItem : AggregateRoot
{
    private WishlistItem() { }

    private WishlistItem(Guid userId, Guid productId, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        ProductId = productId;
        CreatedAt = createdAt;
    }

    public Guid UserId { get; private set; }
    public Guid ProductId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static WishlistItem Create(Guid userId, Guid productId, DateTimeOffset? utcNow = null) =>
        new(userId, productId, utcNow ?? DateTimeOffset.UtcNow);
}
