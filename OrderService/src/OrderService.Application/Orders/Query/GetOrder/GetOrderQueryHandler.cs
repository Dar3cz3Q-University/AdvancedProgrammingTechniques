using ErrorOr;
using MediatR;
using OrderService.Application.Common.Interfaces.Persistence;
using OrderService.Domain.Common.Errors;
using OrderService.Domain.Orders;
using OrderService.Domain.Orders.ValueObjects;

namespace OrderService.Application.Orders.Query.GetOrder;

public sealed class GetOrderQueryHandler(IOrderRepository orders) : IRequestHandler<GetOrderQuery, ErrorOr<Order>>
{
    public async Task<ErrorOr<Order>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await orders.GetOfUserAsync(OrderId.Create(request.OrderId), request.UserId, cancellationToken);

        return order is null ? Errors.Order.NotFound : order;
    }
}
