using System.Net;
using NotificationSystem.Api.IntegrationTests.Common;

namespace NotificationSystem.Api.IntegrationTests.Notifications;

public sealed class NotificationCrudTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Create_ValidNotification_ReturnsScheduledNotification()
    {
        var request = TestData.Notification();

        var response = await Notifications.CreateAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content.Should().BeEquivalentTo(new
        {
            request.Recipient,
            Channel = "Email",
            request.Content,
            TimeZone = "UTC",
            Priority = "Low",
            Status = "Scheduled",
            ScheduledAt = new DateTimeOffset(TestData.FutureNoon, TimeSpan.Zero),
            DeliverAt = new DateTimeOffset(TestData.FutureNoon, TimeSpan.Zero),
            Attempts = 0,
            SentAt = (DateTimeOffset?)null,
        });
        response.Content!.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(1));
        response.Headers?.Location?.ToString().Should().EndWithEquivalentOf($"/api/v1/notifications/{response.Content.Id}");
    }

    [Fact]
    public async Task Create_PushNotificationWithCaseInsensitiveNames_ReturnsCanonicalNames()
    {
        var response = await Notifications.CreateAsync(
            TestData.Notification(recipient: "alerts_topic-1", channel: "push", priority: "HIGH"));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content.Should().BeEquivalentTo(new { Channel = "Push", Priority = "High" });
    }

    [Fact]
    public async Task Create_ScheduledAtInRecipientTimeZone_IsConvertedToUtc()
    {
        var response = await Notifications.CreateAsync(TestData.Notification(timeZone: "Europe/Warsaw"));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var expected = new DateTimeOffset(2030, 1, 15, 11, 0, 0, TimeSpan.Zero);
        response.Content!.ScheduledAt.Should().Be(expected);
        response.Content.DeliverAt.Should().Be(expected);
    }

    [Fact]
    public async Task Create_ScheduledAtInQuietHours_IsDeliveredWhenQuietHoursEnd()
    {
        var scheduledAt = new DateTime(2030, 1, 15, 23, 30, 0, DateTimeKind.Unspecified);

        var response = await Notifications.CreateAsync(TestData.Notification(timeZone: "Europe/Warsaw", scheduledAt: scheduledAt));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content!.ScheduledAt.Should().Be(new DateTimeOffset(2030, 1, 15, 22, 30, 0, TimeSpan.Zero));
        response.Content.DeliverAt.Should().Be(new DateTimeOffset(2030, 1, 16, 7, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public async Task Get_ExistingNotification_ReturnsNotification()
    {
        var created = (await Notifications.CreateAsync(TestData.Notification())).Content!;

        var response = await Notifications.GetAsync(created.Id);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Should().BeEquivalentTo(created, Equivalency.WithDatabasePrecision);
    }

    [Fact]
    public async Task List_ContainsCreatedNotifications()
    {
        var first = (await Notifications.CreateAsync(TestData.Notification())).Content!;
        var second = (await Notifications.CreateAsync(TestData.Notification())).Content!;

        var response = await Notifications.ListAsync();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Should().ContainEquivalentOf(first, Equivalency.WithDatabasePrecision)
            .And.ContainEquivalentOf(second, Equivalency.WithDatabasePrecision);
    }

    [Fact]
    public async Task UnknownNotification_ReturnsNotFound()
    {
        var id = Guid.NewGuid();

        var get = await Notifications.GetAsync(id);
        var sendNow = await Notifications.SendNowAsync(id);
        var cancel = await Notifications.CancelAsync(id);

        new[] { get.StatusCode, sendNow.StatusCode, cancel.StatusCode }.Should().AllBeEquivalentTo(HttpStatusCode.NotFound);
        ProblemResponse.From(get).ErrorCode.Should().Be("Notification.NotFound");
    }
}
