namespace ShoppingCart.Contracts.Carts.Response;

public sealed record CartItemResponse(
    Guid ProductId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal);
