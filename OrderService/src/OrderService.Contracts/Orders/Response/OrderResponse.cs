namespace OrderService.Contracts.Orders.Response;

public sealed record OrderResponse(
    Guid Id,
    Guid CartId,
    List<OrderItemResponse> Items,
    decimal Total,
    DateTimeOffset PlacedAt,
    DateTimeOffset? CustomerNotifiedAt);
