using ErrorOr;
using ShoppingCart.Application.Carts.Command.AddCartItem;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.UnitTests.Carts;

public sealed class AddCartItemCommandHandlerTests : CartHandlerTestBase
{
    [Fact]
    public async Task NewProduct_IsReservedThenSaved()
    {
        var cart = StoredCart();
        var product = Catalog.AddProduct(price: 39.99m);

        var result = await HandleAsync(new AddCartItemCommand(UserId, cart.Id.Value, product.Id, 2));

        result.Value.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            ProductId = product.Id,
            product.Name,
            UnitPrice = 39.99m,
            Quantity = 2,
        });
        Log.Calls.Should().Equal("reserve 2", "save");
    }

    [Fact]
    public async Task ProductAlreadyInCart_ReservesWholeQuantity()
    {
        var product = Catalog.AddProduct();
        var cart = StoredCart((product.Id, 1));

        await HandleAsync(new AddCartItemCommand(UserId, cart.Id.Value, product.Id, 2));

        Log.Calls.Should().Equal("reserve 3", "save");
    }

    [Fact]
    public async Task ReservationFails_ReturnsErrorWithoutSaving()
    {
        var cart = StoredCart();
        var product = Catalog.AddProduct();
        Reservations.SetQuantityError = Errors.Cart.ProductOutOfStock;

        var result = await HandleAsync(new AddCartItemCommand(UserId, cart.Id.Value, product.Id, 1));

        result.FirstError.Should().Be(Errors.Cart.ProductOutOfStock);
        Log.Calls.Should().NotContain("save");
    }

    [Fact]
    public async Task UnknownProduct_ReturnsProductNotFoundWithoutReserving()
    {
        var cart = StoredCart();

        var result = await HandleAsync(new AddCartItemCommand(UserId, cart.Id.Value, Guid.NewGuid(), 1));

        result.FirstError.Should().Be(Errors.Cart.ProductNotFound);
        Log.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task InvalidQuantity_ReturnsErrorWithoutReserving()
    {
        var cart = StoredCart();
        var product = Catalog.AddProduct();

        var result = await HandleAsync(new AddCartItemCommand(UserId, cart.Id.Value, product.Id, 0));

        result.FirstError.Should().Be(Errors.Cart.InvalidQuantity);
        Log.Calls.Should().BeEmpty();
    }

    [Fact]
    public async Task OtherUsersCart_ReturnsNotFound()
    {
        var cart = StoredCart();
        var product = Catalog.AddProduct();

        var result = await HandleAsync(new AddCartItemCommand(Guid.NewGuid(), cart.Id.Value, product.Id, 1));

        result.FirstError.Should().Be(Errors.Cart.NotFound);
        Log.Calls.Should().BeEmpty();
    }

    private Task<ErrorOr<Cart>> HandleAsync(AddCartItemCommand command) =>
        new AddCartItemCommandHandler(Carts, Catalog, Reservations, UnitOfWork, Time).Handle(command, CancellationToken);
}
