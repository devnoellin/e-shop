using EShop.Domain.Common;

namespace EShop.Domain.Accounts;

public sealed class UserAccount : AggregateRoot
{
    private UserAccount() { }

    private UserAccount(string email, string displayName, string phone, string passwordHash, UserRole role, DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        Email = email;
        DisplayName = displayName;
        Phone = phone;
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static UserAccount Create(
        string email,
        string displayName,
        string phone,
        string passwordHash,
        UserRole role = UserRole.Member,
        DateTimeOffset? utcNow = null)
    {
        string normalizedEmail = email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(normalizedEmail) || !normalizedEmail.Contains('@'))
        {
            throw new DomainException(ErrorCodes.ValidationError, "電子信箱格式不正確", 400);
        }

        string trimmedName = displayName.Trim();

        if (trimmedName.Length < 2 || trimmedName.Length > 40)
        {
            throw new DomainException(ErrorCodes.ValidationError, "會員名稱長度需介於 2 至 40 字元", 400);
        }

        return new UserAccount(normalizedEmail, trimmedName, phone.Trim(), passwordHash, role, utcNow ?? DateTimeOffset.UtcNow);
    }

    public void UpdateProfile(string displayName, string phone, DateTimeOffset? utcNow = null)
    {
        string trimmedName = displayName.Trim();

        if (trimmedName.Length < 2 || trimmedName.Length > 40)
        {
            throw new DomainException(ErrorCodes.ValidationError, "會員名稱長度需介於 2 至 40 字元", 400);
        }

        DisplayName = trimmedName;
        Phone = phone.Trim();
        UpdatedAt = utcNow ?? DateTimeOffset.UtcNow;
    }

    public void ChangePassword(string newPasswordHash, DateTimeOffset? utcNow = null)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
        {
            throw new DomainException(ErrorCodes.ValidationError, "密碼不可為空", 400);
        }

        PasswordHash = newPasswordHash;
        UpdatedAt = utcNow ?? DateTimeOffset.UtcNow;
    }

    public void SetRole(UserRole role, DateTimeOffset? utcNow = null)
    {
        Role = role;
        UpdatedAt = utcNow ?? DateTimeOffset.UtcNow;
    }

    public void SetActiveStatus(bool isActive, DateTimeOffset? utcNow = null)
    {
        IsActive = isActive;
        UpdatedAt = utcNow ?? DateTimeOffset.UtcNow;
    }
}
