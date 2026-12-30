using EShop.Domain.Common;

namespace EShop.Domain.Promotions;

public sealed class MemberCoupon : AggregateRoot
{
    private MemberCoupon() { }

    private MemberCoupon(Guid userId, Guid couponId, DateTimeOffset claimedAt)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        CouponId = couponId;
        ClaimedAt = claimedAt;
    }

    public Guid UserId { get; private set; }
    public Guid CouponId { get; private set; }
    public DateTimeOffset ClaimedAt { get; private set; }
    public DateTimeOffset? UsedAt { get; private set; }
    public string? OrderNumber { get; private set; }

    public bool IsUsed => UsedAt.HasValue;

    public static MemberCoupon Create(Guid userId, Guid couponId, DateTimeOffset? utcNow = null) =>
        new(userId, couponId, utcNow ?? DateTimeOffset.UtcNow);

    public void MarkUsed(string orderNumber, DateTimeOffset? utcNow = null)
    {
        if (IsUsed)
        {
            throw new DomainException(ErrorCodes.CouponInvalid, "此優惠券已經核銷使用過", 409);
        }

        UsedAt = utcNow ?? DateTimeOffset.UtcNow;
        OrderNumber = orderNumber;
    }

    public void Release()
    {
        UsedAt = null;
        OrderNumber = null;
    }
}
