using NotificationSystem.Domain.Notifications;
using NotificationSystem.Domain.Notifications.ValueObjects;

namespace NotificationSystem.Application.Common.Interfaces.Persistence;

public interface INotificationRepository
{
    Task<IReadOnlyList<Notification>> ListAsync(CancellationToken cancellationToken);

    Task<Notification?> GetByIdAsync(NotificationId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationId>> ListScheduledDueIdsAsync(DateTimeOffset dueBefore, CancellationToken cancellationToken);

    void Add(Notification notification);
}
