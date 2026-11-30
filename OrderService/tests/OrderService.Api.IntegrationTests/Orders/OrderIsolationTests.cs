using System.Net;
using OrderService.Api.IntegrationTests.Common;

namespace OrderService.Api.IntegrationTests.Orders;

public sealed class OrderIsolationTests(ApiFactory factory) : ApiTestBase(factory)
{
    private readonly Guid _otherUserId = Guid.NewGuid();

    [Fact]
    public async Task OtherUser_CannotGetOrder()
    {
        var cart = CheckedOutCart();
        await CartEvents.PublishAsync(cart);
        var order = await WaitForOrderAsync(cart.CartId);

        var response = await Orders.GetAsync(order.Id, _otherUserId);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ProblemResponse.From(response).ErrorCode.Should().Be("Order.NotFound");
    }

    [Fact]
    public async Task OtherUser_DoesNotSeeOrderInList()
    {
        var cart = CheckedOutCart();
        await CartEvents.PublishAsync(cart);
        await WaitForOrderAsync(cart.CartId);

        var response = await Orders.ListAsync(_otherUserId);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Should().BeEmpty();
    }

    [Fact]
    public async Task MissingUserIdHeader_ReturnsBadRequest()
    {
        using var client = Factory.CreateClient();

        var response = await client.GetAsync(new Uri("/api/v1/orders", UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
