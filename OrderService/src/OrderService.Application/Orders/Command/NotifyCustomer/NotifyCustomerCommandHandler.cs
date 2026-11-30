using ErrorOr;
using MediatR;
using OrderService.Application.Common.Interfaces.Notifications;
using OrderService.Application.Common.Interfaces.Persistence;
using OrderService.Domain.Common.Errors;
using OrderService.Domain.Orders;
using OrderService.Domain.Orders.ValueObjects;
using Shared.Application.Persistence;

namespace OrderService.Application.Orders.Command.NotifyCustomer;

public sealed class NotifyCustomerCommandHandler(
    IOrderRepository orders,
    ICustomerNotifications notifications,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<NotifyCustomerCommand, ErrorOr<Order>>
{
    // The order is marked only after the notification was accepted, so a failure is retried with the next
    // delivery of the message. The price is at-least-once: if saving the mark fails, the customer may get
    // the notification twice, which is better than not at all.
    public async Task<ErrorOr<Order>> Handle(NotifyCustomerCommand request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(OrderId.Create(request.OrderId), cancellationToken);

        if (order is null)
        {
            return Errors.Order.NotFound;
        }

        if (order.CustomerNotifiedAt is not null)
        {
            return order;
        }

        await notifications.NotifyOrderPlacedAsync(order, cancellationToken);
        order.MarkCustomerNotified(timeProvider.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return order;
    }
}
