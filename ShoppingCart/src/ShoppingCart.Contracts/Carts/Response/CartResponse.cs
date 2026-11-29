namespace ShoppingCart.Contracts.Carts.Response;

public sealed record CartResponse(
    Guid Id,
    string Status,
    List<CartItemResponse> Items,
    decimal Total,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
