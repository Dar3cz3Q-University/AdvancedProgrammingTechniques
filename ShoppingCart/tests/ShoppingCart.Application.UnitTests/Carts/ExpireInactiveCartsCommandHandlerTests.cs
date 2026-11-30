using ShoppingCart.Application.Carts.Command.ExpireInactiveCarts;
using ShoppingCart.Application.UnitTests.Common.Fakes;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Application.UnitTests.Carts;

public sealed class ExpireInactiveCartsCommandHandlerTests : CartHandlerTestBase
{
    [Fact]
    public async Task EnqueuesSeparateExpirationOfEveryInactiveCart()
    {
        var queue = new FakeCartExpirationQueue();
        Carts.ToExpire.AddRange([CartId.CreateUnique(), CartId.CreateUnique()]);

        var count = await new ExpireInactiveCartsCommandHandler(Carts, queue, Time)
            .Handle(new ExpireInactiveCartsCommand(), CancellationToken);

        count.Should().Be(2);
        queue.Enqueued.Should().Equal(Carts.ToExpire);
        Carts.RequestedUnchangedSince.Should().Be(Now - Cart.InactivityTimeout);
    }
}
