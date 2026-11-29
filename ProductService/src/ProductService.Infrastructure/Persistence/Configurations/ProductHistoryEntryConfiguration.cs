using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductService.Domain.Products;
using ProductService.Domain.Products.ValueObjects;

namespace ProductService.Infrastructure.Persistence.Configurations;

internal sealed class ProductHistoryEntryConfiguration : IEntityTypeConfiguration<ProductHistoryEntry>
{
    public void Configure(EntityTypeBuilder<ProductHistoryEntry> builder)
    {
        builder.ToTable("ProductHistory");

        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Id)
            .HasConversion(
                id => id.Value,
                value => ProductHistoryEntryId.Create(value))
            .ValueGeneratedNever();

        builder.Property(entry => entry.ProductId)
            .HasConversion(
                id => id.Value,
                value => ProductId.Create(value))
            .IsRequired();

        builder.Property(entry => entry.ChangeType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(entry => entry.PropertyName)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(entry => entry.OldValue);

        builder.Property(entry => entry.NewValue);

        builder.Property(entry => entry.ChangedAt)
            .IsRequired();

        builder.HasIndex(entry => entry.ProductId);
    }
}
