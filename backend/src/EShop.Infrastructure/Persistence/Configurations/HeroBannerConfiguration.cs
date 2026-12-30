using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class HeroBannerConfiguration : IEntityTypeConfiguration<HeroBanner>
{
    public void Configure(EntityTypeBuilder<HeroBanner> builder)
    {
        builder.ToTable("hero_banners");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TitleZh).HasMaxLength(120).IsRequired();
        builder.Property(x => x.TitleEn).HasMaxLength(120).IsRequired();
        builder.Property(x => x.SubtitleZh).HasMaxLength(300).IsRequired();
        builder.Property(x => x.SubtitleEn).HasMaxLength(300).IsRequired();
        builder.Property(x => x.CtaLabelZh).HasMaxLength(60).IsRequired();
        builder.Property(x => x.CtaLabelEn).HasMaxLength(60).IsRequired();
        builder.Property(x => x.CtaLink).HasMaxLength(200).IsRequired();
        builder.Property(x => x.ImageUrl).HasMaxLength(300).IsRequired();
    }
}
