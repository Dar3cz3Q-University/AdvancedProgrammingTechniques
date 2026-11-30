using OrderService.Domain.Orders;

namespace OrderService.Application.Common.Interfaces.Notifications;

public interface ICustomerNotifications
{
    Task NotifyOrderPlacedAsync(Order order, CancellationToken cancellationToken);
}
