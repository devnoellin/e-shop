using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Accounts;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class ShippingAddressConfiguration : IEntityTypeConfiguration<ShippingAddress>
{
    public void Configure(EntityTypeBuilder<ShippingAddress> builder)
    {
        builder.ToTable("shipping_addresses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RecipientName).HasMaxLength(60).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(32).IsRequired();
        builder.Property(x => x.City).HasMaxLength(40).IsRequired();
        builder.Property(x => x.PostalCode).HasMaxLength(16).IsRequired();
        builder.Property(x => x.AddressLine).HasMaxLength(240).IsRequired();
        builder.HasIndex(x => x.UserId);
    }
}
