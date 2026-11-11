using Hangfire;
using NotificationSystem.Application.Common.Interfaces.Scheduling;
using NotificationSystem.Domain.Notifications.ValueObjects;

namespace NotificationSystem.Infrastructure.Scheduling;

internal sealed class HangfireNotificationScheduler(IBackgroundJobClient jobs, TimeProvider timeProvider)
    : INotificationScheduler
{
    public void ScheduleDispatch(NotificationId id, DateTimeOffset at)
    {
        if (at <= timeProvider.GetUtcNow())
        {
            jobs.Enqueue<DispatchNotificationJob>(job => job.ExecuteAsync(id.Value, CancellationToken.None));

            return;
        }

        jobs.Schedule<DispatchNotificationJob>(job => job.ExecuteAsync(id.Value, CancellationToken.None), at);
    }
}
