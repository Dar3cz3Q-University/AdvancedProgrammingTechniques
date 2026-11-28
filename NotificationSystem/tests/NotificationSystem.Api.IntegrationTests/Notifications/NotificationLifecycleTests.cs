using System.Net;
using NotificationSystem.Api.IntegrationTests.Common;

namespace NotificationSystem.Api.IntegrationTests.Notifications;

public sealed class NotificationLifecycleTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task SendNow_ScheduledNotification_MovesDeliveryToNow()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;

        var response = await Notifications.SendNowAsync(created.Id);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);
        response.Content!.Status.Should().Be("Scheduled");
        response.Content.ScheduledAt.Should().Be(created.ScheduledAt);
        response.Content.DeliverAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));
        response.Headers?.Location?.ToString().Should().EndWithEquivalentOf($"/api/v1/notifications/{created.Id}");
        (await Notifications.GetAsync(created.Id)).Content.Should().BeEquivalentTo(response.Content, Equivalency.WithDatabasePrecision);
    }

    [Fact]
    public async Task Cancel_ScheduledNotification_ReturnsCancelledNotification()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;

        var response = await Notifications.CancelAsync(created.Id);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Should().BeEquivalentTo(created with { Status = "Cancelled" }, Equivalency.WithDatabasePrecision);
        (await Notifications.GetAsync(created.Id)).Content.Should().BeEquivalentTo(response.Content, Equivalency.WithDatabasePrecision);
    }

    [Fact]
    public async Task CancelledNotification_CannotBeCancelledOrSentNow()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;
        await Notifications.CancelAsync(created.Id);

        var cancel = await Notifications.CancelAsync(created.Id);
        var sendNow = await Notifications.SendNowAsync(created.Id);

        cancel.StatusCode.Should().Be(HttpStatusCode.Conflict);
        sendNow.StatusCode.Should().Be(HttpStatusCode.Conflict);
        ProblemResponse.From(cancel).ErrorCode.Should().Be("Notification.NotScheduled");
        ProblemResponse.From(sendNow).ErrorCode.Should().Be("Notification.NotScheduled");
        (await Notifications.GetAsync(created.Id)).Content!.Status.Should().Be("Cancelled");
    }
}
