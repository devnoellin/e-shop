namespace EShop.Domain.Common;

public static class ErrorCodes
{
    public const string ValidationError = "VALIDATION_ERROR";
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string Forbidden = "FORBIDDEN";
    public const string AccountEmailExists = "ACCOUNT_EMAIL_EXISTS";
    public const string AccountDisabled = "ACCOUNT_DISABLED";
    public const string NotFound = "NOT_FOUND";
    public const string InsufficientStock = "INSUFFICIENT_STOCK";
    public const string CouponInvalid = "COUPON_INVALID";
    public const string CouponAlreadyClaimed = "COUPON_ALREADY_CLAIMED";
    public const string CouponExhausted = "COUPON_EXHAUSTED";
    public const string InvalidOrderTransition = "INVALID_ORDER_TRANSITION";
    public const string ConcurrencyConflict = "CONCURRENCY_CONFLICT";
    public const string RateLimitExceeded = "RATE_LIMIT_EXCEEDED";
    public const string InternalError = "INTERNAL_ERROR";
}
