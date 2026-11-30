using OrderService.Api.IntegrationTests.Common;

namespace OrderService.Api.IntegrationTests.Orders;

public sealed class OrderNotificationTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task PlacedOrder_NotifiesUserByPushRightAway()
    {
        var notificationId = NotificationSystem.AcceptNotificationOf(UserId);
        var cart = CheckedOutCart();

        await CartEvents.PublishAsync(cart);

        var order = await WaitForNotifiedOrderAsync(cart.CartId);
        NotificationSystem.NotificationsOf(UserId).Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            Recipient = UserId.ToString(),
            Channel = "Push",
            Priority = "High",
        });
        NotificationSystem.NotificationsOf(UserId)[0].Content.Should().Contain(order.Id.ToString());
        NotificationSystem.WasSentNow(notificationId).Should().BeTrue();
    }

    [Fact]
    public async Task NotificationSystemFailsOnce_OrderIsPlacedOnceAndNotificationRetried()
    {
        var notificationId = NotificationSystem.FailFirstNotificationOf(UserId);
        var cart = CheckedOutCart();

        await CartEvents.PublishAsync(cart);

        await WaitForNotifiedOrderAsync(cart.CartId);
        NotificationSystem.NotificationsOf(UserId).Should().HaveCount(2);
        NotificationSystem.WasSentNow(notificationId).Should().BeTrue();
        (await Orders.ListAsync(UserId)).Content.Should().ContainSingle();
    }
}
