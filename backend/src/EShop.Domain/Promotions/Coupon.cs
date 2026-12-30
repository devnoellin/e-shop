using EShop.Domain.Common;

namespace EShop.Domain.Promotions;

public sealed class Coupon : AggregateRoot
{
    private Coupon() { }

    private Coupon(
        string code,
        string titleZh,
        string titleEn,
        string descriptionZh,
        string descriptionEn,
        DiscountType discountType,
        decimal discountValue,
        decimal minOrderAmount,
        decimal? maxDiscountAmount,
        int totalLimit,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        bool isActive)
    {
        Id = Guid.NewGuid();
        Code = code;
        TitleZh = titleZh;
        TitleEn = titleEn;
        DescriptionZh = descriptionZh;
        DescriptionEn = descriptionEn;
        DiscountType = discountType;
        DiscountValue = discountValue;
        MinOrderAmount = minOrderAmount;
        MaxDiscountAmount = maxDiscountAmount;
        TotalLimit = totalLimit;
        ClaimedCount = 0;
        StartsAt = startsAt;
        EndsAt = endsAt;
        IsActive = isActive;
        Version = 1;
    }

    public string Code { get; private set; } = string.Empty;
    public string TitleZh { get; private set; } = string.Empty;
    public string TitleEn { get; private set; } = string.Empty;
    public string DescriptionZh { get; private set; } = string.Empty;
    public string DescriptionEn { get; private set; } = string.Empty;
    public DiscountType DiscountType { get; private set; }
    public decimal DiscountValue { get; private set; }
    public decimal MinOrderAmount { get; private set; }
    public decimal? MaxDiscountAmount { get; private set; }
    public int TotalLimit { get; private set; }
    public int ClaimedCount { get; private set; }
    public DateTimeOffset StartsAt { get; private set; }
    public DateTimeOffset EndsAt { get; private set; }
    public bool IsActive { get; private set; }
    public int Version { get; private set; }

    public static Coupon Create(
        string code,
        string titleZh,
        string titleEn,
        string descriptionZh,
        string descriptionEn,
        DiscountType discountType,
        decimal discountValue,
        decimal minOrderAmount,
        decimal? maxDiscountAmount,
        int totalLimit,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        bool isActive = true)
    {
        string normalizedCode = code.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(normalizedCode) || totalLimit <= 0 || endsAt <= startsAt)
        {
            throw new DomainException(ErrorCodes.ValidationError, "優惠碼、發放數量或有效期間設定不正確", 400);
        }

        if (discountType == DiscountType.Percentage && (discountValue <= 0 || discountValue > 80))
        {
            throw new DomainException(ErrorCodes.ValidationError, "百分比折扣需介於 1% 至 80%", 400);
        }

        if (discountType == DiscountType.FixedAmount && discountValue <= 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "定額折抵金額需大於 0", 400);
        }

        return new Coupon(
            normalizedCode,
            titleZh.Trim(),
            titleEn.Trim(),
            descriptionZh.Trim(),
            descriptionEn.Trim(),
            discountType,
            discountValue,
            Math.Max(0, minOrderAmount),
            maxDiscountAmount,
            totalLimit,
            startsAt,
            endsAt,
            isActive);
    }

    public void ReserveClaim(DateTimeOffset now)
    {
        if (!IsActive || now < StartsAt || now > EndsAt)
        {
            throw new DomainException(ErrorCodes.CouponInvalid, "此優惠券目前未在開放領取期間", 400);
        }

        if (ClaimedCount >= TotalLimit)
        {
            throw new DomainException(ErrorCodes.CouponExhausted, "此優惠券已全數領取完畢", 409);
        }

        ClaimedCount++;
        Version++;
    }

    public DiscountCalculationResult CalculateDiscount(decimal subtotal, decimal baseShippingFee, DateTimeOffset now)
    {
        if (!IsActive || now < StartsAt || now > EndsAt)
        {
            throw new DomainException(ErrorCodes.CouponInvalid, "此優惠券已停用或不在有效期限內", 400);
        }

        if (subtotal < MinOrderAmount)
        {
            throw new DomainException(ErrorCodes.CouponInvalid, $"訂單商品小計需滿 NT$ {MinOrderAmount:N0} 才可使用此優惠券", 400);
        }

        if (DiscountType == DiscountType.FreeShipping)
        {
            return new DiscountCalculationResult(0m, 0m);
        }

        decimal rawDiscount = DiscountType == DiscountType.Percentage
            ? Math.Floor(subtotal * (DiscountValue / 100m))
            : DiscountValue;

        if (MaxDiscountAmount.HasValue && rawDiscount > MaxDiscountAmount.Value)
        {
            rawDiscount = MaxDiscountAmount.Value;
        }

        decimal clampedDiscount = Math.Min(subtotal, Math.Max(0m, rawDiscount));

        return new DiscountCalculationResult(clampedDiscount, baseShippingFee);
    }

    public void UpdateRule(string titleZh, string titleEn, bool isActive, int totalLimit)
    {
        if (totalLimit < ClaimedCount)
        {
            throw new DomainException(ErrorCodes.ValidationError, "發放總上限不可小於已領取張數", 400);
        }

        TitleZh = titleZh.Trim();
        TitleEn = titleEn.Trim();
        IsActive = isActive;
        TotalLimit = totalLimit;
        Version++;
    }
}
