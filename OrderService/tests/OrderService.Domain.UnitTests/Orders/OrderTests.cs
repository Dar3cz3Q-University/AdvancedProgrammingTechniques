using OrderService.Domain.Orders;

namespace OrderService.Domain.UnitTests.Orders;

public sealed class OrderTests
{
    [Fact]
    public void Place_KeepsCartUserAndItems()
    {
        var cartId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var item = new OrderItem(Guid.NewGuid(), "Keyboard", 100m, 1);

        var order = Order.Place(cartId, userId, [item], DateTimeOffset.UtcNow);

        order.CartId.Should().Be(cartId);
        order.UserId.Should().Be(userId);
        order.Items.Should().ContainSingle().Which.Should().Be(item);
    }

    [Fact]
    public void Total_IsSumOfSubtotals()
    {
        var order = Order.Place(
            Guid.NewGuid(),
            Guid.NewGuid(),
            [new OrderItem(Guid.NewGuid(), "Keyboard", 100m, 1), new OrderItem(Guid.NewGuid(), "Mouse", 25.50m, 2)],
            DateTimeOffset.UtcNow);

        order.Items.Select(item => item.Subtotal).Should().Equal(100m, 51m);
        order.Total.Should().Be(151m);
    }

    [Fact]
    public void Place_StoresPlacedAtInUtc()
    {
        var placedAt = new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.FromHours(1));

        var order = Order.Place(Guid.NewGuid(), Guid.NewGuid(), [], placedAt);

        order.PlacedAt.Should().Be(placedAt).And.Subject!.Value.Offset.Should().Be(TimeSpan.Zero);
    }

    [Fact]
    public void Place_LeavesCustomerNotNotified()
    {
        var order = Order.Place(Guid.NewGuid(), Guid.NewGuid(), [], DateTimeOffset.UtcNow);

        order.CustomerNotifiedAt.Should().BeNull();
    }

    [Fact]
    public void MarkCustomerNotified_StoresMomentInUtc()
    {
        var order = Order.Place(Guid.NewGuid(), Guid.NewGuid(), [], DateTimeOffset.UtcNow);
        var now = new DateTimeOffset(2026, 11, 30, 13, 0, 0, TimeSpan.FromHours(1));

        order.MarkCustomerNotified(now);

        order.CustomerNotifiedAt.Should().Be(now).And.Subject!.Value.Offset.Should().Be(TimeSpan.Zero);
    }
}
