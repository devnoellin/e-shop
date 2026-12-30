using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class MarqueeAnnouncementConfiguration : IEntityTypeConfiguration<MarqueeAnnouncement>
{
    public void Configure(EntityTypeBuilder<MarqueeAnnouncement> builder)
    {
        builder.ToTable("marquee_announcements");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TextZh).HasMaxLength(240).IsRequired();
        builder.Property(x => x.TextEn).HasMaxLength(240).IsRequired();
        builder.Property(x => x.LinkUrl).HasMaxLength(200).IsRequired();
    }
}
