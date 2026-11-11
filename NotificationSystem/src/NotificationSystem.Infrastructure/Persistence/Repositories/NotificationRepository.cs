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

    public void Add(Notification notification) => context.Notifications.Add(notification);
}
