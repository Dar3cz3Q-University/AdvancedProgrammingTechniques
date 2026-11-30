namespace ShoppingCart.Contracts.Carts.Events;

// Published to RabbitMQ when a cart is checked out; it is the order request for the orders domain.
public sealed record CartCheckedOut(
    Guid CartId,
    Guid UserId,
    List<CartCheckedOutItem> Items,
    decimal Total,
    DateTimeOffset CheckedOutAt);
