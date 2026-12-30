using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Orders;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ProductNameZh).HasMaxLength(120).IsRequired();
        builder.Property(x => x.ProductNameEn).HasMaxLength(120).IsRequired();
        builder.Property(x => x.VariantLabelZh).HasMaxLength(80).IsRequired();
        builder.Property(x => x.ImageUrl).HasMaxLength(300).IsRequired();
        builder.Property(x => x.UnitPrice).HasPrecision(12, 2);
        builder.Property(x => x.LineTotal).HasPrecision(12, 2);
    }
}
