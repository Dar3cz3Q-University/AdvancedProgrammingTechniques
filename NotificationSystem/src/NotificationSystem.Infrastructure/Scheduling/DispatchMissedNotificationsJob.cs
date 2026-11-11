using MediatR;
using NotificationSystem.Application.Notifications.Command.DispatchMissedNotifications;

namespace NotificationSystem.Infrastructure.Scheduling;

public sealed class DispatchMissedNotificationsJob(ISender sender)
{
    public const string Id = "dispatch-missed-notifications";

    public Task ExecuteAsync(CancellationToken cancellationToken) =>
        sender.Send(new DispatchMissedNotificationsCommand(), cancellationToken);
}
