using MediatR;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Application.Notifications.Query.ListNotifications;

public sealed class ListNotificationsQueryHandler(INotificationRepository notifications)
    : IRequestHandler<ListNotificationsQuery, IReadOnlyList<Notification>>
{
    public Task<IReadOnlyList<Notification>> Handle(ListNotificationsQuery request, CancellationToken cancellationToken) =>
        notifications.ListAsync(cancellationToken);
}
