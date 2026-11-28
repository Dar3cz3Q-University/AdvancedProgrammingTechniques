using Hangfire;
using Hangfire.Common;
using Hangfire.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NotificationSystem.Api.IntegrationTests.Common;
using NotificationSystem.Application.Common.Options;
using NotificationSystem.Infrastructure.Scheduling;

namespace NotificationSystem.Api.IntegrationTests.Notifications;

// The Hangfire server is off in the tests, so jobs stay in its storage, where they can be checked.
public sealed class NotificationSchedulingTests(ApiFactory factory) : ApiTestBase(factory)
{
    private const int MaxJobs = 10_000;

    private IMonitoringApi Monitoring => Factory.Services.GetRequiredService<JobStorage>().GetMonitoringApi();

    [Fact]
    public async Task Create_SchedulesDispatchAtDeliverAt()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;

        var scheduled = Monitoring.ScheduledJobs(0, MaxJobs)
            .Where(job => IsDispatchOf(job.Value.Job, created.Id))
            .ToList();

        scheduled.Should().ContainSingle();
        new DateTimeOffset(scheduled[0].Value.EnqueueAt, TimeSpan.Zero).Should().BeCloseTo(created.DeliverAt, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task SendNow_EnqueuesDispatchImmediately()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;

        await Notifications.SendNowAsync(created.Id);

        Monitoring.EnqueuedJobs("default", 0, MaxJobs)
            .Should().ContainSingle(job => IsDispatchOf(job.Value.Job, created.Id));
    }

    [Fact]
    public void MissedDispatch_IsRegisteredAsRecurringJobWithConfiguredCron()
    {
        var options = Factory.Services.GetRequiredService<IOptions<SchedulingOptions>>().Value;
        using var connection = Factory.Services.GetRequiredService<JobStorage>().GetConnection();

        var recurring = connection.GetRecurringJobs().SingleOrDefault(job => job.Id == DispatchMissedNotificationsJob.Id);

        recurring.Should().NotBeNull();
        recurring!.Cron.Should().Be(options.MissedDispatchCron);
        recurring.Job.Type.Should().Be<DispatchMissedNotificationsJob>();
    }

    private static bool IsDispatchOf(Job? job, Guid notificationId) =>
        job?.Type == typeof(DispatchNotificationJob)
        && job.Method.Name == nameof(DispatchNotificationJob.ExecuteAsync)
        && job.Args[0] is Guid id
        && id == notificationId;
}
