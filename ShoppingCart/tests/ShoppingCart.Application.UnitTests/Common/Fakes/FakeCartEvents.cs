using ShoppingCart.Application.Common.Interfaces.Messaging;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.UnitTests.Common.Fakes;

public sealed class FakeCartEvents(CallLog log) : ICartEvents
{
    public List<Cart> CheckedOut { get; } = [];

    public Task PublishCheckedOutAsync(Cart cart, CancellationToken cancellationToken)
    {
        log.Add("publish");
        CheckedOut.Add(cart);

        return Task.CompletedTask;
    }
}
