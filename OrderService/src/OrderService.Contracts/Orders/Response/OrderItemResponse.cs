namespace OrderService.Contracts.Orders.Response;

public sealed record OrderItemResponse(
    Guid ProductId,
    string Name,
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal);
