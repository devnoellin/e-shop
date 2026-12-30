using EShop.Domain.Accounts;
using EShop.Domain.Catalog;
using EShop.Domain.Common;
using EShop.Domain.Orders;
using EShop.Domain.Promotions;
using Xunit;

namespace EShop.Domain.Tests;

public sealed class CommerceDomainTests
{
    [Fact]
    public void UserAccount_Create_ShouldNormalizeEmailAndDefaultToMember()
    {
        UserAccount account = UserAccount.Create("  Sample@Example.com ", "範例會員", "0900-000-001", "hashed_pw");
        Assert.Equal("sample@example.com", account.Email);
        Assert.Equal(UserRole.Member, account.Role);
        Assert.True(account.IsActive);
    }

    [Fact]
    public void ProductVariant_DeductStock_ShouldIncrementVersionAndPreventOversell()
    {
        Product product = Product.Create(
            "cup", "粗陶杯", "Cup", "副標", "Sub", "描述", "Desc", "陶土", "Clay", "kitchen", 380m, "/img.jpg");
        ProductVariant variant = product.AddVariant("CUP-01", "燕麥白", "Oat", "#EEE", 380m, 5);

        variant.DeductStock(3);
        Assert.Equal(2, variant.StockQuantity);
        Assert.Equal(2, variant.Version);

        DomainException ex = Assert.Throws<DomainException>(() => variant.DeductStock(3));
        Assert.Equal(ErrorCodes.InsufficientStock, ex.Code);
    }

    [Fact]
    public void Coupon_CalculateDiscount_ShouldRespectPercentageCapAndMinSpend()
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        Coupon coupon = Coupon.Create(
            "LINEN12", "88 折", "12% Off", "滿千 88 折", "12% off",
            DiscountType.Percentage, 12m, 1000m, 300m, 100, now.AddDays(-1), now.AddDays(10));

        DiscountCalculationResult capped = coupon.CalculateDiscount(4000m, 0m, now);
        Assert.Equal(300m, capped.DiscountAmount);

        DomainException tooLow = Assert.Throws<DomainException>(() => coupon.CalculateDiscount(800m, 80m, now));
        Assert.Equal(ErrorCodes.CouponInvalid, tooLow.Code);
    }

    [Fact]
    public void Coupon_FreeShipping_ShouldZeroOutShippingFee()
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        Coupon coupon = Coupon.Create(
            "SHIPFREE", "免運券", "Free Ship", "滿 699 免運", "Free shipping",
            DiscountType.FreeShipping, 0m, 699m, null, 50, now.AddDays(-1), now.AddDays(10));

        DiscountCalculationResult result = coupon.CalculateDiscount(900m, 80m, now);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal(0m, result.FinalShippingFee);
    }

    [Fact]
    public void Order_Cancel_ShouldFailWhenAlreadyShipped()
    {
        Order order = Order.Create(
            "ES20261216-10001", Guid.NewGuid(), "idem-1", 1200m, 200m, 80m, "WELCOME200",
            "範例會員", "0900-000-002", "台北市大安區範例路一段 100 號", "CreditCard", "");

        Assert.Equal(1080m, order.GrandTotal);
        order.SetStatus(OrderStatus.Shipped);

        DomainException ex = Assert.Throws<DomainException>(() => order.Cancel());
        Assert.Equal(ErrorCodes.InvalidOrderTransition, ex.Code);
    }

    [Fact]
    public void Order_Create_ShouldValidateTaiwanEInvoiceFormats()
    {
        Order cloudOrder = Order.Create(
            "ES20261216-10002", Guid.NewGuid(), "idem-inv-1", 1000m, 0m, 80m, null,
            "範例會員", "0900-000-002", "台北市大安區範例路一段 100 號", "CreditCard", "",
            InvoiceType.CloudCarrier, "/ab12.+9");
        Assert.Equal("/AB12.+9", cloudOrder.InvoiceCarrier);

        Order companyOrder = Order.Create(
            "ES20261216-10003", Guid.NewGuid(), "idem-inv-2", 1000m, 0m, 80m, null,
            "範例會員", "0900-000-002", "台北市大安區範例路一段 100 號", "CreditCard", "",
            InvoiceType.CompanyTriplicate, null, "24567890", "素物設計有限公司");
        Assert.Equal("24567890", companyOrder.CompanyTaxId);

        Assert.Throws<DomainException>(() => Order.Create(
            "ES20261216-10004", Guid.NewGuid(), "idem-inv-3", 1000m, 0m, 80m, null,
            "範例會員", "0900-000-002", "台北市大安區範例路一段 100 號", "CreditCard", "",
            InvoiceType.CloudCarrier, "INVALID"));

        Assert.Throws<DomainException>(() => Order.Create(
            "ES20261216-10005", Guid.NewGuid(), "idem-inv-4", 1000m, 0m, 80m, null,
            "範例會員", "0900-000-002", "台北市大安區範例路一段 100 號", "CreditCard", "",
            InvoiceType.CompanyTriplicate, null, "1234", "統編太短公司"));

        Assert.Throws<DomainException>(() => Order.Create(
            "ES20261216-10006", Guid.NewGuid(), "idem-inv-5", 1000m, 0m, 80m, null,
            "範例會員", "0900-000-002", "台北市大安區範例路一段 100 號", "CreditCard", "",
            InvoiceType.Donation, null, null, null, "12"));
    }
}
