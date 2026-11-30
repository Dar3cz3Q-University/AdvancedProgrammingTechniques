using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderService.Domain.Orders;
using OrderService.Domain.Orders.ValueObjects;

namespace OrderService.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id)
            .HasConversion(
                id => id.Value,
                value => OrderId.Create(value))
            .ValueGeneratedNever();

        builder.Property(order => order.CartId)
            .IsRequired();

        builder.Property(order => order.UserId)
            .IsRequired();

        builder.Property(order => order.PlacedAt)
            .IsRequired();

        builder.Ignore(order => order.Total);

        builder.OwnsMany(order => order.Items, items =>
        {
            items.ToTable("OrderItems");
            items.WithOwner().HasForeignKey("OrderId");
            items.HasKey("OrderId", nameof(OrderItem.ProductId));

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
        builder.Navigation(order => order.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(order => order.CartId)
            .IsUnique();

        builder.HasIndex(order => order.UserId);
    }
}
