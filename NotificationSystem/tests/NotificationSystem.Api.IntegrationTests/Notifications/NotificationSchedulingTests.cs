using Hangfire;
using Hangfire.Common;
using Hangfire.Storage;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NotificationSystem.Api.IntegrationTests.Common;
using NotificationSystem.Application.Common.Options;
using NotificationSystem.Application.Notifications.Command.DispatchMissedNotifications;
using NotificationSystem.Domain.Notifications.ValueObjects;
using NotificationSystem.Infrastructure.Persistence;
using NotificationSystem.Infrastructure.Scheduling;

namespace NotificationSystem.Api.IntegrationTests.Notifications;

// The Hangfire server is off in the tests, so jobs stay in its storage, where they can be checked.
public sealed class NotificationSchedulingTests(ApiFactory factory) : ApiTestBase(factory)
{
    private const int _maxJobs = 10_000;

    private IMonitoringApi Monitoring => Factory.Services.GetRequiredService<JobStorage>().GetMonitoringApi();

    private TimeSpan GracePeriod =>
        Factory.Services.GetRequiredService<IOptions<SchedulingOptions>>().Value.MissedDispatchGracePeriod;

    [Fact]
    public async Task Create_SchedulesDispatchAtDeliverAt()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;

        var scheduled = Monitoring.ScheduledJobs(0, _maxJobs)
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

        Monitoring.EnqueuedJobs("default", 0, _maxJobs)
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

    [Fact]
    public async Task MissedDispatch_ScheduledNotificationPastGracePeriod_IsEnqueued()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;
        await SetDeliverAtAsync(created.Id, DateTimeOffset.UtcNow - GracePeriod - TimeSpan.FromMinutes(1));

        await RunMissedDispatchAsync();

        Monitoring.EnqueuedJobs("default", 0, _maxJobs)
            .Should().ContainSingle(job => IsDispatchOf(job.Value.Job, created.Id));
    }

    [Fact]
    public async Task MissedDispatch_NotificationStillWithinGracePeriod_IsLeftToItsOwnJob()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;
        await SetDeliverAtAsync(created.Id, DateTimeOffset.UtcNow - (GracePeriod / 2));

        await RunMissedDispatchAsync();

        Monitoring.EnqueuedJobs("default", 0, _maxJobs)
            .Should().NotContain(job => IsDispatchOf(job.Value.Job, created.Id));
    }

    [Fact]
    public async Task MissedDispatch_CancelledNotification_IsSkipped()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;
        await Notifications.CancelAsync(created.Id);
        await SetDeliverAtAsync(created.Id, DateTimeOffset.UtcNow - GracePeriod - TimeSpan.FromMinutes(1));

        await RunMissedDispatchAsync();

        Monitoring.EnqueuedJobs("default", 0, _maxJobs)
            .Should().NotContain(job => IsDispatchOf(job.Value.Job, created.Id));
    }

    // The API never accepts a delivery time in the past, so a missed notification is made directly in the database.
    private async Task SetDeliverAtAsync(Guid notificationId, DateTimeOffset deliverAt)
    {
        using var scope = Factory.Services.CreateScope();
        var id = NotificationId.Create(notificationId);

        var updated = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Notifications
            .Where(notification => notification.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(notification => notification.DeliverAt, deliverAt));

        updated.Should().Be(1);
    }

    // What the recurring Hangfire job does every minute.
    private async Task RunMissedDispatchAsync()
    {
        using var scope = Factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ISender>().Send(new DispatchMissedNotificationsCommand());
    }

    private static bool IsDispatchOf(Job? job, Guid notificationId) =>
        job?.Type == typeof(DispatchNotificationJob)
        && job.Method.Name == nameof(DispatchNotificationJob.ExecuteAsync)
        && job.Args[0] is Guid id
        && id == notificationId;
}
