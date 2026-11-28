using NotificationSystem.Api.IntegrationTests.Common;

namespace NotificationSystem.Api.IntegrationTests.Notifications;

public sealed class NotificationDeliveryTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Dispatch_EmailNotification_IsSentByEmailWorker()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;

        await DispatchAsync(created.Id);

        var sent = await WaitForStatusAsync(created.Id, "Sent");
        sent.Attempts.Should().Be(1);
        sent.SentAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));
        Factory.EmailSender.Sent.Should().ContainSingle(id => id == created.Id);
        Factory.PushSender.Sent.Should().NotContain(created.Id);
    }

    [Fact]
    public async Task Dispatch_PushNotification_IsSentByPushWorker()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification(recipient: "alerts", channel: "Push"))).Content!;

        await DispatchAsync(created.Id);

        await WaitForStatusAsync(created.Id, "Sent");
        Factory.PushSender.Sent.Should().ContainSingle(id => id == created.Id);
        Factory.EmailSender.Sent.Should().NotContain(created.Id);
    }

    [Fact]
    public async Task DispatchTwice_SendsNotificationOnce()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;

        await DispatchAsync(created.Id);
        await DispatchAsync(created.Id);

        var sent = await WaitForStatusAsync(created.Id, "Sent");
        sent.Attempts.Should().Be(1);
        Factory.EmailSender.Sent.Should().ContainSingle(id => id == created.Id);
    }

    [Fact]
    public async Task Dispatch_CancelledNotification_IsNotSent()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;
        await Notifications.CancelAsync(created.Id);

        await DispatchAsync(created.Id);

        (await Notifications.GetAsync(created.Id)).Content!.Status.Should().Be("Cancelled");
        Factory.EmailSender.Sent.Should().NotContain(created.Id);
    }

    [Fact]
    public async Task FailedAttempt_IsRetried()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;
        Factory.EmailSender.FailNextAttempts(created.Id, 1);

        await DispatchAsync(created.Id);

        var sent = await WaitForStatusAsync(created.Id, "Sent");
        sent.Attempts.Should().Be(2);
        Factory.EmailSender.Sent.Should().ContainSingle(id => id == created.Id);
    }

    [Fact]
    public async Task EveryAttemptFailing_MarksNotificationFailed()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;
        Factory.EmailSender.FailNextAttempts(created.Id, 3);

        await DispatchAsync(created.Id);

        var failed = await WaitForStatusAsync(created.Id, "Failed");
        failed.Attempts.Should().Be(3);
        failed.SentAt.Should().BeNull();
        Factory.EmailSender.Sent.Should().NotContain(created.Id);
    }
}
