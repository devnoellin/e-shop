using EShop.Domain.Common;

namespace EShop.Domain.Accounts;

public sealed class RefreshToken : AggregateRoot
{
    private RefreshToken() { }

    private RefreshToken(Guid userId, string token, DateTimeOffset expiresAt, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Token = token;
        ExpiresAt = expiresAt;
        CreatedAt = createdAt;
    }

    public Guid UserId { get; private set; }
    public string Token { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public bool IsActive(DateTimeOffset now) => RevokedAt is null && ExpiresAt > now;

    public static RefreshToken Create(Guid userId, string token, DateTimeOffset expiresAt, DateTimeOffset? utcNow = null) =>
        new(userId, token, expiresAt, utcNow ?? DateTimeOffset.UtcNow);

    public void Revoke(DateTimeOffset? utcNow = null)
    {
        RevokedAt = utcNow ?? DateTimeOffset.UtcNow;
    }
}
