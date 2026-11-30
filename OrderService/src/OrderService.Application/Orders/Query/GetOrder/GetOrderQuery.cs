using ErrorOr;
using MediatR;
using OrderService.Domain.Orders;

namespace OrderService.Application.Orders.Query.GetOrder;

public sealed record GetOrderQuery(Guid UserId, Guid OrderId) : IRequest<ErrorOr<Order>>;
