using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EShop.Domain.Catalog;

namespace EShop.Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Slug).HasMaxLength(60).IsRequired();
        builder.Property(x => x.NameZh).HasMaxLength(60).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(60).IsRequired();
        builder.HasIndex(x => x.Slug).IsUnique();
    }
}
