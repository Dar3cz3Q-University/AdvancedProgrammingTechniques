using System.Net;
using ShoppingCart.Api.IntegrationTests.Common;
using ShoppingCart.Contracts.Carts.Request;

namespace ShoppingCart.Api.IntegrationTests.Carts;

public sealed class CartTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Create_ReturnsEmptyOpenCart()
    {
        var response = await Carts.CreateAsync(UserId);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content.Should().BeEquivalentTo(new { Status = "Open", Items = Array.Empty<object>(), Total = 0m });
        response.Headers?.Location?.ToString().Should().EndWithEquivalentOf($"/api/v1/carts/{response.Content!.Id}");
    }

    [Fact]
    public async Task Create_WhileUserHasOpenCart_ReturnsConflict()
    {
        await CreateCartAsync();

        var response = await Carts.CreateAsync(UserId);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        ProblemResponse.From(response).ErrorCode.Should().Be("Cart.AlreadyOpen");
    }

    [Fact]
    public async Task Create_AfterCheckOut_ReturnsNewCart()
    {
        var cart = await CreateCartAsync();
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(ProductService.AddProduct().Id), UserId);
        await Carts.CheckOutAsync(cart.Id, UserId);

        var response = await Carts.CreateAsync(UserId);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content!.Id.Should().NotBe(cart.Id);
    }

    [Fact]
    public async Task AddItem_TakesNameAndPriceFromProductService()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct(price: 39.99m);

        var response = await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content!.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            ProductId = product.Id,
            product.Name,
            UnitPrice = 39.99m,
            Quantity = 1,
            Subtotal = 39.99m,
        });
        response.Content.Total.Should().Be(39.99m);
    }

    [Fact]
    public async Task Get_ReturnsItemsAndTotal()
    {
        var cart = await CreateCartAsync();
        var book = ProductService.AddProduct(price: 39.99m);
        var phone = ProductService.AddProduct(price: 1999.00m);
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(book.Id), UserId);
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(book.Id), UserId);
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(phone.Id), UserId);

        var response = await Carts.GetAsync(cart.Id, UserId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content!.Items.Should().BeEquivalentTo(
        [
            new { ProductId = book.Id, Quantity = 2, Subtotal = 79.98m },
            new { ProductId = phone.Id, Quantity = 1, Subtotal = 1999.00m },
        ]);
        response.Content.Total.Should().Be(2078.98m);
    }

    [Fact]
    public async Task RemoveItem_RemovesOnePiece()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct();
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);

        var first = await Carts.RemoveItemAsync(cart.Id, product.Id, UserId);
        var second = await Carts.RemoveItemAsync(cart.Id, product.Id, UserId);

        first.Content!.Items.Should().ContainSingle().Which.Quantity.Should().Be(1);
        second.Content!.Items.Should().BeEmpty();
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task RemoveItem_ProductNotInCart_ReturnsNotFound()
    {
        var cart = await CreateCartAsync();

        var response = await Carts.RemoveItemAsync(cart.Id, Guid.NewGuid(), UserId);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ProblemResponse.From(response).ErrorCode.Should().Be("Cart.ItemNotFound");
    }

    [Fact]
    public async Task AddItem_UnknownProduct_ReturnsNotFound()
    {
        var cart = await CreateCartAsync();

        var response = await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(Guid.NewGuid()), UserId);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ProblemResponse.From(response).ErrorCode.Should().Be("Cart.ProductNotFound");
    }

    [Fact]
    public async Task AddAndRemove_SetReservedQuantityOfProduct()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct();

        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);
        await Carts.RemoveItemAsync(cart.Id, product.Id, UserId);
        await Carts.RemoveItemAsync(cart.Id, product.Id, UserId);

        ProductService.ReservedQuantities(cart.Id, product.Id).Should().Equal(1, 2, 1, 0);
    }

    [Fact]
    public async Task AddItem_SeveralPieces_ReservesThemAtOnce()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct(price: 10.00m);

        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id, Quantity: 3), UserId);
        var response = await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id, Quantity: 2), UserId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content!.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Quantity = 5, Subtotal = 50.00m });
        ProductService.ReservedQuantities(cart.Id, product.Id).Should().Equal(3, 5);
    }

    [Fact]
    public async Task AddItem_QuantityBelowOne_ReturnsBadRequestWithoutReserving()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct();

        var response = await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id, Quantity: 0), UserId);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ProblemResponse.From(response).Errors.Keys.Should().Equal("Quantity");
        ProductService.ReservedQuantities(cart.Id, product.Id).Should().BeEmpty();
    }

    [Fact]
    public async Task AddItem_ProductOutOfStock_ReturnsConflictAndLeavesCartUnchanged()
    {
        var cart = await CreateCartAsync();

        var response = await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(ProductService.AddOutOfStockProduct().Id), UserId);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        ProblemResponse.From(response).ErrorCode.Should().Be("Cart.ProductOutOfStock");
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task AddItem_ReservationFails_ReturnsServerErrorAndLeavesCartUnchanged()
    {
        var cart = await CreateCartAsync();

        var response = await Carts.AddItemAsync(
            cart.Id,
            new AddCartItemRequest(ProductService.AddProductWithFailingReservations().Id),
            UserId);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task RemoveItem_ProductDeletedFromCatalog_IsStillRemoved()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct();
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);
        ProductService.DeleteProduct(product.Id);

        var response = await Carts.RemoveItemAsync(cart.Id, product.Id, UserId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task AddItem_ProductServiceFails_ReturnsServerErrorAndLeavesCartUnchanged()
    {
        var cart = await CreateCartAsync();

        var response = await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(ProductService.AddFailingProduct()), UserId);

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task CheckOut_CartWithItems_ConfirmsReservationAndReturnsCheckedOutCart()
    {
        var cart = await CreateCartAsync();
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(ProductService.AddProduct().Id), UserId);

        var response = await Carts.CheckOutAsync(cart.Id, UserId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content!.Status.Should().Be("CheckedOut");
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Status.Should().Be("CheckedOut");
        ProductService.WasConfirmed(cart.Id).Should().BeTrue();
    }

    [Fact]
    public async Task CheckOut_PublishesCartCheckedOutWithItemsAndTotal()
    {
        var cart = await CreateCartAsync();
        var keyboard = ProductService.AddProduct(price: 100m);
        var mouse = ProductService.AddProduct(price: 25.50m);
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(keyboard.Id), UserId);
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(mouse.Id, Quantity: 2), UserId);

        var checkedOut = (await Carts.CheckOutAsync(cart.Id, UserId)).Content!;

        var message = await Factory.CartEvents.WaitForCheckedOutAsync(cart.Id);
        message.Should().BeEquivalentTo(new
        {
            CartId = cart.Id,
            UserId,
            Items = new[]
            {
                new { ProductId = keyboard.Id, keyboard.Name, UnitPrice = 100m, Quantity = 1, Subtotal = 100m },
                new { ProductId = mouse.Id, mouse.Name, UnitPrice = 25.50m, Quantity = 2, Subtotal = 51m },
            },
            Total = 151m,
            CheckedOutAt = checkedOut.UpdatedAt,
        });
    }

    [Fact]
    public async Task CheckOut_EmptyCart_ReturnsConflict()
    {
        var cart = await CreateCartAsync();

        var response = await Carts.CheckOutAsync(cart.Id, UserId);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        ProblemResponse.From(response).ErrorCode.Should().Be("Cart.Empty");
    }

    [Fact]
    public async Task CheckedOutCart_CannotBeChanged()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct();
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);
        await Carts.CheckOutAsync(cart.Id, UserId);

        var add = await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);
        var remove = await Carts.RemoveItemAsync(cart.Id, product.Id, UserId);
        var checkOut = await Carts.CheckOutAsync(cart.Id, UserId);

        new[] { add, remove, checkOut }.Should().AllSatisfy(response =>
        {
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
            ProblemResponse.From(response).ErrorCode.Should().Be("Cart.NotOpen");
        });
    }

    [Fact]
    public async Task UnknownCart_ReturnsNotFound()
    {
        var response = await Carts.GetAsync(Guid.NewGuid(), UserId);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ProblemResponse.From(response).ErrorCode.Should().Be("Cart.NotFound");
    }

    [Fact]
    public async Task RequestWithoutUserId_ReturnsBadRequest()
    {
        var response = await Factory.CreateClient().PostAsync(
            new Uri("/api/v1/carts", UriKind.Relative),
            content: null,
            TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
