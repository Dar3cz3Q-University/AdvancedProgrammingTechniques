using System.Net;
using OrderService.Api.IntegrationTests.Common;

namespace OrderService.Api.IntegrationTests.Orders;

public sealed class OrderTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task CartCheckedOut_PlacesOrderWithCartItems()
    {
        var cart = CheckedOutCart();

        await CartEvents.PublishAsync(cart);

        var order = await WaitForOrderAsync(cart.CartId);
        order.Should().BeEquivalentTo(new
        {
            cart.CartId,
            Items = cart.Items.Select(item => new { item.ProductId, item.Name, item.UnitPrice, item.Quantity, item.Subtotal }),
            Total = 151m,
            PlacedAt = cart.CheckedOutAt,
        });
    }

    [Fact]
    public async Task GetById_ReturnsOrder()
    {
        var cart = CheckedOutCart();
        await CartEvents.PublishAsync(cart);
        var placed = await WaitForNotifiedOrderAsync(cart.CartId);

        var response = await Orders.GetAsync(placed.Id, UserId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Should().BeEquivalentTo(placed);
    }

    [Fact]
    public async Task GetById_UnknownOrder_ReturnsNotFound()
    {
        var response = await Orders.GetAsync(Guid.NewGuid(), UserId);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ProblemResponse.From(response).ErrorCode.Should().Be("Order.NotFound");
    }

    [Fact]
    public async Task List_ReturnsUsersOrdersNewestFirst()
    {
        var older = CheckedOutCart(CheckedOutAt(1));
        var newer = CheckedOutCart(CheckedOutAt(2));
        await CartEvents.PublishAsync(older);
        await CartEvents.PublishAsync(newer);
        await WaitForOrderAsync(older.CartId);
        await WaitForOrderAsync(newer.CartId);

        var response = await Orders.ListAsync(UserId);

        response.Content!.Select(order => order.CartId).Should().Equal(newer.CartId, older.CartId);
    }

    [Fact]
    public async Task SameCartCheckedOutManyTimes_PlacesOneOrder()
    {
        var cart = CheckedOutCart();
        var later = CheckedOutCart(CheckedOutAt(1));

        // The broker may deliver a message more than once, also to consumers running in parallel.
        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => CartEvents.PublishAsync(cart)));
        await CartEvents.PublishAsync(later);
        await WaitForOrderAsync(cart.CartId);
        await WaitForOrderAsync(later.CartId);

        var response = await Orders.ListAsync(UserId);

        response.Content!.Select(order => order.CartId).Should().BeEquivalentTo([cart.CartId, later.CartId]);
    }
}
