using ErrorOr;
using MediatR;
using OrderService.Domain.Orders;
using Shared.Application.Behaviors;

namespace OrderService.Application.Orders.Command.PlaceOrder;

public sealed record PlaceOrderCommand(
    Guid CartId,
    Guid UserId,
    IReadOnlyList<PlaceOrderItem> Items,
    DateTimeOffset PlacedAt) : IRequest<ErrorOr<Order>>, IRetriedOnConcurrencyConflict;

public sealed record PlaceOrderItem(Guid ProductId, string Name, decimal UnitPrice, int Quantity);
