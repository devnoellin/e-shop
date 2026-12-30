using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class MemberCouponConfiguration : IEntityTypeConfiguration<MemberCoupon>
{
    public void Configure(EntityTypeBuilder<MemberCoupon> builder)
    {
        builder.ToTable("member_coupons");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.OrderNumber).HasMaxLength(40);
        builder.HasIndex(x => new { x.UserId, x.CouponId }).IsUnique();
    }
}
