using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Infrastructure.Persistence.Configurations;

internal sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Carts");

        builder.HasKey(cart => cart.Id);
        builder.Property(cart => cart.Id)
            .HasConversion(
                id => id.Value,
                value => CartId.Create(value))
            .ValueGeneratedNever();

        builder.Property(cart => cart.UserId)
            .IsRequired();

        builder.Property(cart => cart.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(cart => cart.CreatedAt)
            .IsRequired();

        builder.Property(cart => cart.UpdatedAt)
            .IsRequired();

        // PostgreSQL's xmin changes with every update of the cart row, and every change of the cart
        // (items included) updates UpdatedAt, so a concurrent change of the same cart is detected.
        builder.Property<uint>("Version")
            .IsRowVersion();

        builder.Ignore(cart => cart.Total);

        builder.OwnsMany(cart => cart.Items, items =>
        {
            items.ToTable("CartItems");
            items.WithOwner().HasForeignKey("CartId");
            items.HasKey("CartId", nameof(CartItem.ProductId));

            items.Property(item => item.ProductId)
                .ValueGeneratedNever();

            items.Property(item => item.Name)
                .HasMaxLength(256)
                .IsRequired();

            items.Property(item => item.UnitPrice)
                .HasPrecision(18, 2)
                .IsRequired();

            items.Property(item => item.Quantity)
                .IsRequired();

            items.Ignore(item => item.Subtotal);
        });
        builder.Navigation(cart => cart.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // A user has at most one open cart.
        builder.HasIndex(cart => cart.UserId)
            .IsUnique()
            .HasFilter($"\"Status\" = '{nameof(CartStatus.Open)}'");
    }
}
