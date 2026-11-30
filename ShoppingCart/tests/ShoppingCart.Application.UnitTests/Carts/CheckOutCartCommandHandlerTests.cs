using ErrorOr;
using ShoppingCart.Application.Carts.Command.CheckOutCart;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.UnitTests.Carts;

public sealed class CheckOutCartCommandHandlerTests : CartHandlerTestBase
{
    [Fact]
    public async Task ConfirmsReservationAndPublishesOrderRequestBeforeSaving()
    {
        var cart = StoredCart((Guid.NewGuid(), 1));

        var result = await HandleAsync(new CheckOutCartCommand(UserId, cart.Id.Value));

        result.Value.Status.Should().Be(CartStatus.CheckedOut);
        Events.CheckedOut.Should().ContainSingle().Which.Should().BeSameAs(cart);
        Log.Calls.Should().Equal("confirm", "publish", "save");
    }

    [Fact]
    public async Task EmptyCart_ReturnsEmptyWithoutConfirming()
    {
        var cart = StoredCart();

        var result = await HandleAsync(new CheckOutCartCommand(UserId, cart.Id.Value));

        result.FirstError.Should().Be(Errors.Cart.Empty);
        Log.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task OtherUsersCart_ReturnsNotFound()
    {
        var cart = StoredCart((Guid.NewGuid(), 1));

        var result = await HandleAsync(new CheckOutCartCommand(Guid.NewGuid(), cart.Id.Value));

        result.FirstError.Should().Be(Errors.Cart.NotFound);
        Log.Calls.Should().BeEmpty();
    }

    private Task<ErrorOr<Cart>> HandleAsync(CheckOutCartCommand command) =>
        new CheckOutCartCommandHandler(Carts, Reservations, Events, UnitOfWork, Time).Handle(command, CancellationToken);
}
