using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Orders;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.OrderNumber).HasMaxLength(40).IsRequired();
        builder.Property(x => x.IdempotencyKey).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(24).IsRequired();
        builder.Property(x => x.Subtotal).HasPrecision(12, 2);
        builder.Property(x => x.DiscountAmount).HasPrecision(12, 2);
        builder.Property(x => x.ShippingFee).HasPrecision(12, 2);
        builder.Property(x => x.GrandTotal).HasPrecision(12, 2);
        builder.Property(x => x.AppliedCouponCode).HasMaxLength(40);
        builder.Property(x => x.RecipientName).HasMaxLength(60).IsRequired();
        builder.Property(x => x.RecipientPhone).HasMaxLength(32).IsRequired();
        builder.Property(x => x.ShippingAddressText).HasMaxLength(300).IsRequired();
        builder.Property(x => x.PaymentMethod).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Note).HasMaxLength(400).IsRequired();
        builder.Property(x => x.InvoiceType).HasConversion<string>().HasMaxLength(24).IsRequired();
        builder.Property(x => x.InvoiceCarrier).HasMaxLength(32);
        builder.Property(x => x.CompanyTaxId).HasMaxLength(16);
        builder.Property(x => x.CompanyTitle).HasMaxLength(120);
        builder.Property(x => x.DonationCode).HasMaxLength(16);
        builder.Property(x => x.ReturnReason).HasMaxLength(80);
        builder.Property(x => x.ReturnNote).HasMaxLength(400);
        builder.HasIndex(x => x.OrderNumber).IsUnique();
        builder.HasIndex(x => new { x.UserId, x.IdempotencyKey }).IsUnique();
        builder.HasMany(x => x.Items).WithOne().HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}
