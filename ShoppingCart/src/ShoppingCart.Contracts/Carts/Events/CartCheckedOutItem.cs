namespace ShoppingCart.Contracts.Carts.Events;

public sealed record CartCheckedOutItem(
    Guid ProductId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal);
