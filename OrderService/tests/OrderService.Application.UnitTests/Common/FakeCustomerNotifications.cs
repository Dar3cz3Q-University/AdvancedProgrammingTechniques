using OrderService.Application.Common.Interfaces.Notifications;
using OrderService.Domain.Orders;

namespace OrderService.Application.UnitTests.Common;

public sealed class FakeCustomerNotifications : ICustomerNotifications
{
    public List<Order> Notified { get; } = [];

    public bool Fails { get; set; }

    public Task NotifyOrderPlacedAsync(Order order, CancellationToken cancellationToken)
    {
        if (Fails)
        {
            throw new HttpRequestException("NotificationSystem is unavailable.");
        }

        Notified.Add(order);

        return Task.CompletedTask;
    }
}
