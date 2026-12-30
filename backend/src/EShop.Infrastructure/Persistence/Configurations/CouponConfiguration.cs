using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("coupons");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(40).IsRequired();
        builder.Property(x => x.TitleZh).HasMaxLength(120).IsRequired();
        builder.Property(x => x.TitleEn).HasMaxLength(120).IsRequired();
        builder.Property(x => x.DescriptionZh).HasMaxLength(300).IsRequired();
        builder.Property(x => x.DescriptionEn).HasMaxLength(300).IsRequired();
        builder.Property(x => x.DiscountType).HasConversion<string>().HasMaxLength(24).IsRequired();
        builder.Property(x => x.DiscountValue).HasPrecision(12, 2);
        builder.Property(x => x.MinOrderAmount).HasPrecision(12, 2);
        builder.Property(x => x.MaxDiscountAmount).HasPrecision(12, 2);
        builder.Property(x => x.Version).IsConcurrencyToken();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}
