using ErrorOr;
using MediatR;
using OrderService.Application.Common.Interfaces.Persistence;
using OrderService.Domain.Orders;

namespace OrderService.Application.Orders.Query.ListOrders;

public sealed class ListOrdersQueryHandler(IOrderRepository orders)
    : IRequestHandler<ListOrdersQuery, ErrorOr<List<Order>>>
{
    public async Task<ErrorOr<List<Order>>> Handle(ListOrdersQuery request, CancellationToken cancellationToken) =>
        await orders.ListOfUserAsync(request.UserId, cancellationToken);
}
