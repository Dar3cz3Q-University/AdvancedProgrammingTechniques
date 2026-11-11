using Microsoft.EntityFrameworkCore;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Domain.Notifications;
using NotificationSystem.Domain.Notifications.ValueObjects;

namespace NotificationSystem.Infrastructure.Persistence.Repositories;

internal sealed class NotificationRepository(AppDbContext context) : INotificationRepository
{
    public async Task<IReadOnlyList<Notification>> ListAsync(CancellationToken cancellationToken) =>
        await context.Notifications
            .AsNoTracking()
            .OrderByDescending(notification => notification.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<Notification?> GetByIdAsync(NotificationId id, CancellationToken cancellationToken) =>
        context.Notifications.FirstOrDefaultAsync(notification => notification.Id == id, cancellationToken);

    public async Task<IReadOnlyList<NotificationId>> ListScheduledDueIdsAsync(
        DateTimeOffset dueBefore,
        CancellationToken cancellationToken) =>
        await context.Notifications
            .Where(notification => notification.Status == NotificationStatus.Scheduled
                && notification.DeliverAt <= dueBefore)
            .OrderBy(notification => notification.DeliverAt)
            .Select(notification => notification.Id)
            .ToListAsync(cancellationToken);

    public void Add(Notification notification) => context.Notifications.Add(notification);
}
