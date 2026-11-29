namespace ShoppingCart.Domain.Carts;

public sealed class CartItem
{
    internal CartItem(Guid productId, string name, decimal unitPrice)
    {
        ProductId = productId;
        Name = name;
        UnitPrice = unitPrice;
        Quantity = 1;
    }

    public Guid ProductId { get; private set; }

    public string Name { get; private set; }

    // The price when the product was first added, so the total doesn't change behind the user's back.
    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal Subtotal => UnitPrice * Quantity;

    internal void Increase() => Quantity++;

    internal void Decrease() => Quantity--;
}
