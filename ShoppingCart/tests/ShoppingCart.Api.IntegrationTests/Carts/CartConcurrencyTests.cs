using System.Net;
using ShoppingCart.Api.IntegrationTests.Common;
using ShoppingCart.Contracts.Carts.Request;

namespace ShoppingCart.Api.IntegrationTests.Carts;

// One user changing the same cart from several devices at once: no operation may be lost.
public sealed class CartConcurrencyTests(ApiFactory factory) : ApiTestBase(factory)
{
    private const int _devices = 5;

    [Fact]
    public async Task ConcurrentAddsOfSameProduct_AreAllCounted()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct();

        var responses = await Task.WhenAll(Enumerable.Range(0, _devices)
            .Select(_ => Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId)));

        responses.Should().AllSatisfy(response => response.StatusCode.Should().Be(HttpStatusCode.OK));
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Items.Should().ContainSingle().Which.Quantity.Should().Be(_devices);
    }

    [Fact]
    public async Task ConcurrentAddsOfDifferentProducts_AreAllAdded()
    {
        var cart = await CreateCartAsync();
        var products = Enumerable.Range(0, _devices).Select(_ => ProductService.AddProduct()).ToList();

        var responses = await Task.WhenAll(products
            .Select(product => Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId)));

        responses.Should().AllSatisfy(response => response.StatusCode.Should().Be(HttpStatusCode.OK));
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Items.Select(item => item.ProductId)
            .Should().BeEquivalentTo(products.Select(product => product.Id));
    }

    [Fact]
    public async Task ConcurrentAddsAndRemoves_AreAllApplied()
    {
        var cart = await CreateCartAsync();
        var product = ProductService.AddProduct();
        for (var i = 0; i < 3; i++)
        {
            await Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId);
        }

        var responses = await Task.WhenAll(
            Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId),
            Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId),
            Carts.AddItemAsync(cart.Id, new AddCartItemRequest(product.Id), UserId),
            Carts.RemoveItemAsync(cart.Id, product.Id, UserId),
            Carts.RemoveItemAsync(cart.Id, product.Id, UserId));

        responses.Should().AllSatisfy(response => response.StatusCode.Should().Be(HttpStatusCode.OK));
        (await Carts.GetAsync(cart.Id, UserId)).Content!.Items.Should().ContainSingle().Which.Quantity.Should().Be(4);
    }
}
