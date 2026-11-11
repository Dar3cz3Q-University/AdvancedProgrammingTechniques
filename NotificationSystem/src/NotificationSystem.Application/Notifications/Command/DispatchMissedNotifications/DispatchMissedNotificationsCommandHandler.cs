using MediatR;
using Microsoft.Extensions.Options;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Application.Common.Interfaces.Scheduling;
using NotificationSystem.Application.Common.Options;

namespace NotificationSystem.Application.Notifications.Command.DispatchMissedNotifications;

public sealed class DispatchMissedNotificationsCommandHandler(
    INotificationRepository notifications,
    INotificationScheduler scheduler,
    IOptions<SchedulingOptions> options,
    TimeProvider timeProvider) : IRequestHandler<DispatchMissedNotificationsCommand, int>
{
    public async Task<int> Handle(DispatchMissedNotificationsCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var missed = await notifications.ListScheduledDueIdsAsync(
            now - options.Value.MissedDispatchGracePeriod,
            cancellationToken);

        foreach (var id in missed)
        {
            scheduler.ScheduleDispatch(id, now);
        }

        return missed.Count;
    }
}
