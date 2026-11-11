using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Application.Common.Interfaces.Messaging;

public interface INotificationQueue
{
    Task EnqueueAsync(Notification notification, CancellationToken cancellationToken);
}
