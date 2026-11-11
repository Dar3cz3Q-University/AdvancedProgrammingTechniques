using MediatR;
using NotificationSystem.Application.Notifications.Command.DispatchNotification;

namespace NotificationSystem.Infrastructure.Scheduling;

public sealed class DispatchNotificationJob(ISender sender)
{
    public Task ExecuteAsync(Guid notificationId, CancellationToken cancellationToken) =>
        sender.Send(new DispatchNotificationCommand(notificationId), cancellationToken);
}
