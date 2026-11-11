using ErrorOr;
using MediatR;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Domain.Notifications;
using Shared.Application.Persistence;

namespace NotificationSystem.Application.Notifications.Command.CreateNotification;

public sealed class CreateNotificationCommandHandler(
    INotificationRepository notifications,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<CreateNotificationCommand, ErrorOr<Notification>>
{
    public async Task<ErrorOr<Notification>> Handle(
        CreateNotificationCommand request,
        CancellationToken cancellationToken)
    {
        var notification = Notification.Create(
            request.Recipient,
            request.Channel,
            request.Content,
            request.TimeZone,
            request.Priority,
            request.ScheduledAt,
            NotificationRules.QuietHours,
            timeProvider.GetUtcNow());

        if (notification.IsError)
        {
            return notification.Errors;
        }

        notifications.Add(notification.Value);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return notification;
    }
}
