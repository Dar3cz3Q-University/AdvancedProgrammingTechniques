using ErrorOr;
using MediatR;
using OrderService.Domain.Orders;

namespace OrderService.Application.Orders.Command.NotifyCustomer;

public sealed record NotifyCustomerCommand(Guid OrderId) : IRequest<ErrorOr<Order>>;
