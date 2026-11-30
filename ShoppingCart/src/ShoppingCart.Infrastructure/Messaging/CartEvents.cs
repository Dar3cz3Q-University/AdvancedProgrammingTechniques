using MassTransit;
using ShoppingCart.Application.Common.Interfaces.Messaging;
using ShoppingCart.Contracts.Carts.Events;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Infrastructure.Messaging;

// With the bus outbox the message is only stored in the cart's DbContext and sent after SaveChanges succeeds,
// so a checkout is never saved without its order request, and a failed checkout never sends one.
internal sealed class CartEvents(IPublishEndpoint publishEndpoint) : ICartEvents
{
    public Task PublishCheckedOutAsync(Cart cart, CancellationToken cancellationToken) =>
        publishEndpoint.Publish(
            new CartCheckedOut(
                cart.Id.Value,
                cart.UserId,
                [.. cart.Items.Select(item => new CartCheckedOutItem(
                    item.ProductId,
                    item.Name,
                    item.UnitPrice,
                    item.Quantity,
                    item.Subtotal))],
                cart.Total,
                cart.UpdatedAt),
            cancellationToken);
}
