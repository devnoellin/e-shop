using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Catalog;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("product_variants");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Sku).HasMaxLength(60).IsRequired();
        builder.Property(x => x.LabelZh).HasMaxLength(80).IsRequired();
        builder.Property(x => x.LabelEn).HasMaxLength(80).IsRequired();
        builder.Property(x => x.ColorHex).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Price).HasPrecision(12, 2);
        builder.Property(x => x.Version).IsConcurrencyToken();
        builder.HasIndex(x => x.Sku).IsUnique();
    }
}
