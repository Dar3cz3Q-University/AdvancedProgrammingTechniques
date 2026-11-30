using ErrorOr;
using MediatR;
using OrderService.Domain.Orders;

namespace OrderService.Application.Orders.Query.ListOrders;

public sealed record ListOrdersQuery(Guid UserId) : IRequest<ErrorOr<List<Order>>>;
