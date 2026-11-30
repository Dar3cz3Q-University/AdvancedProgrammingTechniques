using OrderService.Application.Orders.Command.NotifyCustomer;
using OrderService.Application.UnitTests.Common;
using OrderService.Domain.Orders;

namespace OrderService.Application.UnitTests.Orders;

public sealed class NotifyCustomerCommandHandlerTests
{
    private static readonly DateTimeOffset _now = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    private readonly FakeOrderRepository _orders = new();
    private readonly FakeCustomerNotifications _notifications = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Handle_NotNotifiedOrder_NotifiesAndMarksOrder()
    {
        var order = PlacedOrder();

        var result = await Handler().Handle(new NotifyCustomerCommand(order.Id.Value), TestContext.Current.CancellationToken);

        result.Value.Should().BeSameAs(order);
        _notifications.Notified.Should().ContainSingle().Which.Should().BeSameAs(order);
        order.CustomerNotifiedAt.Should().Be(_now);
        _unitOfWork.Saves.Should().Be(1);
    }

    [Fact]
    public async Task Handle_AlreadyNotifiedOrder_DoesNotNotifyAgain()
    {
        var order = PlacedOrder();
        order.MarkCustomerNotified(_now.AddMinutes(-1));

        await Handler().Handle(new NotifyCustomerCommand(order.Id.Value), TestContext.Current.CancellationToken);

        _notifications.Notified.Should().BeEmpty();
        _unitOfWork.Saves.Should().Be(0);
    }

    [Fact]
    public async Task Handle_NotificationFails_LeavesOrderNotNotified()
    {
        var order = PlacedOrder();
        _notifications.Fails = true;

        var handle = () => Handler().Handle(new NotifyCustomerCommand(order.Id.Value), TestContext.Current.CancellationToken);

        await handle.Should().ThrowAsync<HttpRequestException>();
        order.CustomerNotifiedAt.Should().BeNull();
        _unitOfWork.Saves.Should().Be(0);
    }

    [Fact]
    public async Task Handle_UnknownOrder_ReturnsNotFound()
    {
        var result = await Handler().Handle(new NotifyCustomerCommand(Guid.NewGuid()), TestContext.Current.CancellationToken);

        result.FirstError.Code.Should().Be("Order.NotFound");
        _notifications.Notified.Should().BeEmpty();
    }

    private Order PlacedOrder()
    {
        var order = Order.Place(Guid.NewGuid(), Guid.NewGuid(), [new OrderItem(Guid.NewGuid(), "Keyboard", 100m, 1)], _now);
        _orders.Add(order);

        return order;
    }

    private NotifyCustomerCommandHandler Handler() =>
        new(_orders, _notifications, _unitOfWork, new FixedTimeProvider(_now));
}
