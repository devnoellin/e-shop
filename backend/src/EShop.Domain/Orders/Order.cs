using System.Text.RegularExpressions;
using EShop.Domain.Common;

namespace EShop.Domain.Orders;

public sealed partial class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = [];

    private Order() { }

    private Order(
        string orderNumber,
        Guid userId,
        string idempotencyKey,
        decimal subtotal,
        decimal discountAmount,
        decimal shippingFee,
        string? appliedCouponCode,
        string recipientName,
        string recipientPhone,
        string shippingAddressText,
        string paymentMethod,
        string note,
        InvoiceType invoiceType,
        string? invoiceCarrier,
        string? companyTaxId,
        string? companyTitle,
        string? donationCode,
        DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        OrderNumber = orderNumber;
        UserId = userId;
        IdempotencyKey = idempotencyKey;
        Status = OrderStatus.Paid;
        Subtotal = subtotal;
        DiscountAmount = discountAmount;
        ShippingFee = shippingFee;
        GrandTotal = Math.Max(0m, subtotal - discountAmount + shippingFee);
        AppliedCouponCode = appliedCouponCode;
        RecipientName = recipientName;
        RecipientPhone = recipientPhone;
        ShippingAddressText = shippingAddressText;
        PaymentMethod = paymentMethod;
        Note = note;
        InvoiceType = invoiceType;
        InvoiceCarrier = invoiceCarrier;
        CompanyTaxId = companyTaxId;
        CompanyTitle = companyTitle;
        DonationCode = donationCode;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    public string OrderNumber { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal ShippingFee { get; private set; }
    public decimal GrandTotal { get; private set; }
    public string? AppliedCouponCode { get; private set; }
    public string RecipientName { get; private set; } = string.Empty;
    public string RecipientPhone { get; private set; } = string.Empty;
    public string ShippingAddressText { get; private set; } = string.Empty;
    public string PaymentMethod { get; private set; } = string.Empty;
    public string Note { get; private set; } = string.Empty;
    public InvoiceType InvoiceType { get; private set; }
    public string? InvoiceCarrier { get; private set; }
    public string? CompanyTaxId { get; private set; }
    public string? CompanyTitle { get; private set; }
    public string? DonationCode { get; private set; }
    public string? ReturnReason { get; private set; }
    public string? ReturnNote { get; private set; }
    public DateTimeOffset? ReturnRequestedAt { get; private set; }
    public DateTimeOffset? RefundedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public static Order Create(
        string orderNumber,
        Guid userId,
        string idempotencyKey,
        decimal subtotal,
        decimal discountAmount,
        decimal shippingFee,
        string? appliedCouponCode,
        string recipientName,
        string recipientPhone,
        string shippingAddressText,
        string paymentMethod,
        string note,
        InvoiceType invoiceType = InvoiceType.CloudCarrier,
        string? invoiceCarrier = null,
        string? companyTaxId = null,
        string? companyTitle = null,
        string? donationCode = null,
        DateTimeOffset? utcNow = null)
    {
        if (string.IsNullOrWhiteSpace(recipientName) || string.IsNullOrWhiteSpace(shippingAddressText))
        {
            throw new DomainException(ErrorCodes.ValidationError, "收件人姓名與收件地址為必填", 400);
        }

        (string? cleanCarrier, string? cleanTaxId, string? cleanTitle, string? cleanDonation) =
            ValidateInvoice(invoiceType, invoiceCarrier, companyTaxId, companyTitle, donationCode);

        return new Order(
            orderNumber,
            userId,
            idempotencyKey,
            subtotal,
            discountAmount,
            shippingFee,
            appliedCouponCode,
            recipientName.Trim(),
            recipientPhone.Trim(),
            shippingAddressText.Trim(),
            paymentMethod.Trim(),
            note.Trim(),
            invoiceType,
            cleanCarrier,
            cleanTaxId,
            cleanTitle,
            cleanDonation,
            utcNow ?? DateTimeOffset.UtcNow);
    }

    private static (string? Carrier, string? TaxId, string? Title, string? Donation) ValidateInvoice(
        InvoiceType type,
        string? carrier,
        string? taxId,
        string? title,
        string? donation)
    {
        if (type == InvoiceType.CloudCarrier)
        {
            string normalized = (carrier ?? string.Empty).Trim().ToUpperInvariant();

            if (!string.IsNullOrEmpty(normalized) && !MobileCarrierRegex().IsMatch(normalized))
            {
                throw new DomainException(ErrorCodes.ValidationError, "手機條碼載具格式須為 / 加上 7 碼英數符號", 400);
            }

            return (string.IsNullOrEmpty(normalized) ? null : normalized, null, null, null);
        }

        if (type == InvoiceType.CompanyTriplicate)
        {
            string normalizedTax = (taxId ?? string.Empty).Trim();
            string normalizedTitle = (title ?? string.Empty).Trim();

            if (!TaxIdRegex().IsMatch(normalizedTax) || string.IsNullOrWhiteSpace(normalizedTitle))
            {
                throw new DomainException(ErrorCodes.ValidationError, "三聯式發票須填寫 8 碼統一編號與公司抬頭", 400);
            }

            return (null, normalizedTax, normalizedTitle, null);
        }

        string normalizedDonation = (donation ?? string.Empty).Trim();

        if (!DonationCodeRegex().IsMatch(normalizedDonation))
        {
            throw new DomainException(ErrorCodes.ValidationError, "愛心捐贈碼須為 3 至 7 位數字", 400);
        }

        return (null, null, null, normalizedDonation);
    }

    public void AddItem(Guid productId, Guid variantId, string productNameZh, string productNameEn, string variantLabelZh, string imageUrl, decimal unitPrice, int quantity)
    {
        _items.Add(OrderItem.Create(Id, productId, variantId, productNameZh, productNameEn, variantLabelZh, imageUrl, unitPrice, quantity));
    }

    public void Cancel(DateTimeOffset? utcNow = null)
    {
        if (Status is not (OrderStatus.Pending or OrderStatus.Paid))
        {
            throw new DomainException(ErrorCodes.InvalidOrderTransition, "此訂單狀態已不可取消", 409);
        }

        Status = OrderStatus.Cancelled;
        UpdatedAt = utcNow ?? DateTimeOffset.UtcNow;
    }

    public void RequestReturn(string reason, string note, DateTimeOffset? utcNow = null)
    {
        if (Status is not (OrderStatus.Shipped or OrderStatus.Completed))
        {
            throw new DomainException(ErrorCodes.InvalidOrderTransition, "僅已出貨或已完成之訂單可申請退貨", 409);
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException(ErrorCodes.ValidationError, "請選擇退貨原因", 400);
        }

        Status = OrderStatus.ReturnRequested;
        ReturnReason = reason.Trim();
        ReturnNote = note.Trim();
        ReturnRequestedAt = utcNow ?? DateTimeOffset.UtcNow;
        UpdatedAt = ReturnRequestedAt.Value;
    }

    public void ApproveReturn(DateTimeOffset? utcNow = null)
    {
        if (Status != OrderStatus.ReturnRequested)
        {
            throw new DomainException(ErrorCodes.InvalidOrderTransition, "此訂單目前非退貨審核狀態", 409);
        }

        Status = OrderStatus.Refunded;
        RefundedAt = utcNow ?? DateTimeOffset.UtcNow;
        UpdatedAt = RefundedAt.Value;
    }

    public void RejectReturn(DateTimeOffset? utcNow = null)
    {
        if (Status != OrderStatus.ReturnRequested)
        {
            throw new DomainException(ErrorCodes.InvalidOrderTransition, "此訂單目前非退貨審核狀態", 409);
        }

        Status = OrderStatus.Completed;
        UpdatedAt = utcNow ?? DateTimeOffset.UtcNow;
    }

    public void SetStatus(OrderStatus nextStatus, DateTimeOffset? utcNow = null)
    {
        if (Status is OrderStatus.Cancelled or OrderStatus.Completed or OrderStatus.Refunded)
        {
            throw new DomainException(ErrorCodes.InvalidOrderTransition, "已結案的訂單無法再變更狀態", 409);
        }

        Status = nextStatus;
        UpdatedAt = utcNow ?? DateTimeOffset.UtcNow;
    }

    [GeneratedRegex(@"^\/[0-9A-Z.+\-]{7}$")]
    private static partial Regex MobileCarrierRegex();

    [GeneratedRegex(@"^\d{8}$")]
    private static partial Regex TaxIdRegex();

    [GeneratedRegex(@"^\d{3,7}$")]
    private static partial Regex DonationCodeRegex();
}
