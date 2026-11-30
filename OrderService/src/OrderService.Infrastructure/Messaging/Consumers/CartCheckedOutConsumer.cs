using ErrorOr;
using MassTransit;
using MediatR;
using OrderService.Application.Orders.Command.NotifyCustomer;
using OrderService.Application.Orders.Command.PlaceOrder;
using ShoppingCart.Contracts.Carts.Events;

namespace OrderService.Infrastructure.Messaging.Consumers;

// Placing the order and notifying the customer are separate steps, each safe to repeat. If the notification
// fails, the redelivered message finds the order already placed and only retries the notification.
internal sealed class CartCheckedOutConsumer(ISender sender) : IConsumer<CartCheckedOut>
{
    public async Task Consume(ConsumeContext<CartCheckedOut> context)
    {
        var message = context.Message;
        var order = await sender.Send(
            new PlaceOrderCommand(
                message.CartId,
                message.UserId,
                [.. message.Items.Select(item => new PlaceOrderItem(
                    item.ProductId,
                    item.Name,
                    item.UnitPrice,
                    item.Quantity))],
                message.CheckedOutAt),
            context.CancellationToken);
        EnsureSuccess(order, message);

        var notified = await sender.Send(new NotifyCustomerCommand(order.Value.Id.Value), context.CancellationToken);
        EnsureSuccess(notified, message);
    }

    // Throwing hands the message back to MassTransit, which retries it and finally moves it to the error queue.
    private static void EnsureSuccess(IErrorOr result, CartCheckedOut message)
    {
        if (result.IsError)
        {
            throw new InvalidOperationException(
                $"Order for cart {message.CartId} was not handled: {result.Errors![0].Description}");
        }
    }
}
