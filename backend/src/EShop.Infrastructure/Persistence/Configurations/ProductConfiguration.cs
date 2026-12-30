using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Catalog;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(100).IsRequired();
        builder.Property(x => x.NameZh).HasMaxLength(120).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(120).IsRequired();
        builder.Property(x => x.SubtitleZh).HasMaxLength(200).IsRequired();
        builder.Property(x => x.SubtitleEn).HasMaxLength(200).IsRequired();
        builder.Property(x => x.DescriptionZh).HasMaxLength(1200).IsRequired();
        builder.Property(x => x.DescriptionEn).HasMaxLength(1200).IsRequired();
        builder.Property(x => x.MaterialZh).HasMaxLength(400).IsRequired();
        builder.Property(x => x.MaterialEn).HasMaxLength(400).IsRequired();
        builder.Property(x => x.CategorySlug).HasMaxLength(60).IsRequired();
        builder.Property(x => x.BasePrice).HasPrecision(12, 2);
        builder.Property(x => x.ImageUrl).HasMaxLength(300).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.CategorySlug);
        builder.HasMany(x => x.Variants).WithOne().HasForeignKey(v => v.ProductId).OnDelete(DeleteBehavior.Cascade);
    }
}
