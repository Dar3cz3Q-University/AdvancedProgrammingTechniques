using ErrorOr;
using ShoppingCart.Application.Carts.Command.ExpireCart;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.UnitTests.Carts;

public sealed class ExpireCartCommandHandlerTests : CartHandlerTestBase
{
    [Fact]
    public async Task InactiveCart_IsSavedAsExpiredThenReleasedAndRemoved()
    {
        var cart = StoredCart((Guid.NewGuid(), 1));
        Time.Now = Now + Cart.InactivityTimeout;

        var result = await HandleAsync(cart);

        result.IsError.Should().BeFalse();
        Log.Calls.Should().Equal("save", "release", "save");
        Carts.Removed.Should().ContainSingle().Which.Should().BeSameAs(cart);
    }

    [Fact]
    public async Task RecentlyChangedCart_StaysWithoutRelease()
    {
        var cart = StoredCart((Guid.NewGuid(), 1));
        Time.Now = Now + Cart.InactivityTimeout - TimeSpan.FromSeconds(1);

        var result = await HandleAsync(cart);

        result.FirstError.Should().Be(Errors.Cart.StillActive);
        Log.Calls.Should().BeEmpty();
        Carts.Removed.Should().BeEmpty();
    }

    [Fact]
    public async Task ReleaseFails_CartStaysExpiredForNextAttempt()
    {
        var cart = StoredCart((Guid.NewGuid(), 1));
        Time.Now = Now + Cart.InactivityTimeout;
        Reservations.ReleaseFails = true;

        var handle = () => HandleAsync(cart);

        await handle.Should().ThrowAsync<HttpRequestException>();
        cart.Status.Should().Be(CartStatus.Expired);
        Log.Calls.Should().Equal("save", "release");
        Carts.Removed.Should().BeEmpty();
    }

    [Fact]
    public async Task AlreadyDeletedCart_Succeeds()
    {
        var result = await new ExpireCartCommandHandler(Carts, Reservations, UnitOfWork, Time)
            .Handle(new ExpireCartCommand(Guid.NewGuid()), CancellationToken);

        result.IsError.Should().BeFalse();
        Log.Calls.Should().BeEmpty();
    }

    private Task<ErrorOr<Success>> HandleAsync(Cart cart) =>
        new ExpireCartCommandHandler(Carts, Reservations, UnitOfWork, Time)
            .Handle(new ExpireCartCommand(cart.Id.Value), CancellationToken);
}
