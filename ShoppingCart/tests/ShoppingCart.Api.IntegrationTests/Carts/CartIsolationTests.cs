using System.Net;
using ShoppingCart.Api.IntegrationTests.Common;
using ShoppingCart.Contracts.Carts.Request;

namespace ShoppingCart.Api.IntegrationTests.Carts;

public sealed class CartIsolationTests(ApiFactory factory) : ApiTestBase(factory)
{
    private readonly Guid _otherUserId = Guid.NewGuid();

    [Fact]
    public async Task CartOfAnotherUser_IsNotFoundAndStaysUnchanged()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct();
        await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);

        var get = await Carts.GetAsync(cart.Id, _otherUserId);
        var add = await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), _otherUserId);
        var remove = await Carts.RemoveItemAsync(cart.Id, product.Id, _otherUserId);
        var checkOut = await Carts.CheckOutAsync(cart.Id, _otherUserId);

        new[] { get.StatusCode, add.StatusCode, remove.StatusCode, checkOut.StatusCode }
            .Should().AllBeEquivalentTo(HttpStatusCode.NotFound);
        var own = (await Carts.GetAsync(cart.Id, UserId)).Content!;
        own.Status.Should().Be("Open");
        own.Items.Should().ContainSingle().Which.Quantity.Should().Be(1);
    }

    [Fact]
    public async Task UsersHaveTheirOwnOpenCarts()
    {
        var own = await Carts.CreateAsync(UserId);
        var other = await Carts.CreateAsync(_otherUserId);

        own.StatusCode.Should().Be(HttpStatusCode.Created);
        other.StatusCode.Should().Be(HttpStatusCode.Created);
        own.Content!.Id.Should().NotBe(other.Content!.Id);
    }
}
