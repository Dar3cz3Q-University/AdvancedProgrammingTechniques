using ShoppingCart.Application.Common.Interfaces.Scheduling;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Application.UnitTests.Common.Fakes;

public sealed class FakeCartExpirationQueue : ICartExpirationQueue
{
    public List<CartId> Enqueued { get; } = [];

    public void Enqueue(CartId id) => Enqueued.Add(id);
}
