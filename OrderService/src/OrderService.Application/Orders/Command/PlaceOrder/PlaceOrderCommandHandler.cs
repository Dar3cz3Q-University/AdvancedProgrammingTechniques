using ErrorOr;
using MediatR;
using OrderService.Application.Common.Interfaces.Persistence;
using OrderService.Domain.Orders;
using Shared.Application.Persistence;

namespace OrderService.Application.Orders.Command.PlaceOrder;

public sealed class PlaceOrderCommandHandler(IOrderRepository orders, IUnitOfWork unitOfWork)
    : IRequestHandler<PlaceOrderCommand, ErrorOr<Order>>
{
    // A checked-out cart becomes exactly one order. The broker may deliver the same message again, so an
    // existing order is returned as is. When two deliveries race, the unique index on CartId rejects the
    // second insert and the retried command finds the first one's order.
    public async Task<ErrorOr<Order>> Handle(PlaceOrderCommand request, CancellationToken cancellationToken)
    {
        var existing = await orders.GetByCartIdAsync(request.CartId, cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        var order = Order.Place(
            request.CartId,
            request.UserId,
            request.Items.Select(item => new OrderItem(item.ProductId, item.Name, item.UnitPrice, item.Quantity)),
            request.PlacedAt);
        orders.Add(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return order;
    }
}
