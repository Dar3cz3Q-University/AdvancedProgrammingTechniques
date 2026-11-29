using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductService.Domain.Products;
using ProductService.Domain.Products.ValueObjects;

namespace ProductService.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(product => product.Id);
        builder.Property(product => product.Id)
            .HasConversion(
                id => id.Value,
                value => ProductId.Create(value))
            .ValueGeneratedNever();

        builder.Property(product => product.Name)
            .HasColumnType("citext")
            .IsRequired();

        builder.Property(product => product.Category)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(product => product.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(product => product.Quantity)
            .IsRequired();

        builder.Property<uint>("Version")
            .IsRowVersion();

        builder.HasIndex(product => product.Name)
            .IsUnique();
    }
}
