using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductService.Domain.Products.ValueObjects;
using ProductService.Domain.Reservations;
using ProductService.Domain.Reservations.ValueObjects;

namespace ProductService.Infrastructure.Persistence.Configurations;

internal sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations");

        builder.HasKey(reservation => reservation.Id);
        builder.Property(reservation => reservation.Id)
            .HasConversion(
                id => id.Value,
                value => ReservationId.Create(value))
            .ValueGeneratedNever();

        builder.Property(reservation => reservation.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(reservation => reservation.CreatedAt)
            .IsRequired();

        builder.Property(reservation => reservation.UpdatedAt)
            .IsRequired();

        builder.Property<uint>("Version")
            .IsRowVersion();

        // Lines refer to products by id only, so deleting a product doesn't depend on its reservations.
        builder.OwnsMany(reservation => reservation.Lines, lines =>
        {
            lines.ToTable("ReservationLines");
            lines.WithOwner().HasForeignKey("ReservationId");
            lines.HasKey("ReservationId", nameof(ReservationLine.ProductId));

            lines.Property(line => line.ProductId)
                .HasConversion(
                    id => id.Value,
                    value => ProductId.Create(value))
                .ValueGeneratedNever();

            lines.Property(line => line.Quantity)
                .IsRequired();
        });
        builder.Navigation(reservation => reservation.Lines)
            .HasField("_lines")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
