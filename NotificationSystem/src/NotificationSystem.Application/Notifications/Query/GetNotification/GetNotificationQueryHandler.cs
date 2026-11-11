using ErrorOr;
using MediatR;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Domain.Common.Errors;
using NotificationSystem.Domain.Notifications;
using NotificationSystem.Domain.Notifications.ValueObjects;

namespace NotificationSystem.Application.Notifications.Query.GetNotification;

public sealed class GetNotificationQueryHandler(INotificationRepository notifications)
    : IRequestHandler<GetNotificationQuery, ErrorOr<Notification>>
{
    public async Task<ErrorOr<Notification>> Handle(GetNotificationQuery request, CancellationToken cancellationToken)
    {
        var notification = await notifications.GetByIdAsync(NotificationId.Create(request.Id), cancellationToken);

        return notification is null ? Errors.Notification.NotFound : notification;
    }
}
