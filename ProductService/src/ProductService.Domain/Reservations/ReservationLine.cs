using ProductService.Domain.Products.ValueObjects;

namespace ProductService.Domain.Reservations;

public sealed class ReservationLine
{
    internal ReservationLine(ProductId productId, int quantity)
    {
        ProductId = productId;
        Quantity = quantity;
    }

    public ProductId ProductId { get; private set; }

    public int Quantity { get; private set; }

    internal void SetQuantity(int quantity) => Quantity = quantity;
}
