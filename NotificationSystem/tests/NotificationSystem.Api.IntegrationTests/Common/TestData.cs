using NotificationSystem.Contracts.Notifications.Request;

namespace NotificationSystem.Api.IntegrationTests.Common;

public static class TestData
{
    // A winter day well in the future: Europe/Warsaw is then UTC+1 and noon is outside quiet hours (22:00-08:00).
    public static readonly DateTime FutureNoon = new(2030, 1, 15, 12, 0, 0, DateTimeKind.Unspecified);

    public static CreateNotificationRequest Notification(
        string? recipient = null,
        string channel = "Email",
        string content = "Hello from the integration tests",
        string timeZone = "UTC",
        string priority = "Low",
        DateTime? scheduledAt = null) => new(
            recipient ?? $"{Guid.NewGuid():N}@example.com",
            channel,
            content,
            timeZone,
            priority,
            scheduledAt ?? FutureNoon);
}
