using ErrorOr;
using ShoppingCart.Application.Carts.Command.RemoveCartItem;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.UnitTests.Carts;

public sealed class RemoveCartItemCommandHandlerTests : CartHandlerTestBase
{
    private readonly Guid _productId = Guid.NewGuid();

    [Fact]
    public async Task RemovesOnePieceAndReservesTheRest()
    {
        var cart = StoredCart((_productId, 2));

        var result = await HandleAsync(new RemoveCartItemCommand(UserId, cart.Id.Value, _productId));

        result.Value.QuantityOf(_productId).Should().Be(1);
        Log.Calls.Should().Equal("reserve 1", "save");
    }

    [Fact]
    public async Task ProductDeletedFromCatalog_StillLeavesCart()
    {
        var cart = StoredCart((_productId, 1));
        Reservations.SetQuantityError = Errors.Cart.ProductNotFound;

        var result = await HandleAsync(new RemoveCartItemCommand(UserId, cart.Id.Value, _productId));

        result.Value.Items.Should().BeEmpty();
        Log.Calls.Should().Equal("reserve 0", "save");
    }

    [Fact]
    public async Task ReleaseFails_ReturnsErrorWithoutSaving()
    {
        var cart = StoredCart((_productId, 1));
        var failure = Error.Failure("Reservation.Failed");
        Reservations.SetQuantityError = failure;

        var result = await HandleAsync(new RemoveCartItemCommand(UserId, cart.Id.Value, _productId));

        result.FirstError.Should().Be(failure);
        Log.Calls.Should().NotContain("save");
    }

    [Fact]
    public async Task ProductNotInCart_ReturnsItemNotFoundWithoutReleasing()
    {
        var cart = StoredCart();

        var result = await HandleAsync(new RemoveCartItemCommand(UserId, cart.Id.Value, _productId));

        result.FirstError.Should().Be(Errors.Cart.ItemNotFound);
        Log.Calls.Should().BeEmpty();
    }

    private Task<ErrorOr<Cart>> HandleAsync(RemoveCartItemCommand command) =>
        new RemoveCartItemCommandHandler(Carts, Reservations, UnitOfWork, Time).Handle(command, CancellationToken);
}
