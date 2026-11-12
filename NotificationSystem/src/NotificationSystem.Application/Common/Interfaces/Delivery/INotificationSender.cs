using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Application.Common.Interfaces.Delivery;

public interface INotificationSender
{
    NotificationChannel Channel { get; }

    Task SendAsync(Notification notification, CancellationToken cancellationToken);
}
