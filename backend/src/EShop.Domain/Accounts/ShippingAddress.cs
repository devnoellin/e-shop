using EShop.Domain.Common;

namespace EShop.Domain.Accounts;

public sealed class ShippingAddress : AggregateRoot
{
    private ShippingAddress() { }

    private ShippingAddress(
        Guid userId,
        string recipientName,
        string phone,
        string city,
        string postalCode,
        string addressLine,
        bool isDefault,
        DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        RecipientName = recipientName;
        Phone = phone;
        City = city;
        PostalCode = postalCode;
        AddressLine = addressLine;
        IsDefault = isDefault;
        CreatedAt = createdAt;
    }

    public Guid UserId { get; private set; }
    public string RecipientName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string PostalCode { get; private set; } = string.Empty;
    public string AddressLine { get; private set; } = string.Empty;
    public bool IsDefault { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static ShippingAddress Create(
        Guid userId,
        string recipientName,
        string phone,
        string city,
        string postalCode,
        string addressLine,
        bool isDefault,
        DateTimeOffset? utcNow = null)
    {
        if (string.IsNullOrWhiteSpace(recipientName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(addressLine))
        {
            throw new DomainException(ErrorCodes.ValidationError, "收件人、電話與詳細地址為必填欄位", 400);
        }

        return new ShippingAddress(
            userId,
            recipientName.Trim(),
            phone.Trim(),
            city.Trim(),
            postalCode.Trim(),
            addressLine.Trim(),
            isDefault,
            utcNow ?? DateTimeOffset.UtcNow);
    }

    public void SetDefault(bool isDefault) => IsDefault = isDefault;
}
