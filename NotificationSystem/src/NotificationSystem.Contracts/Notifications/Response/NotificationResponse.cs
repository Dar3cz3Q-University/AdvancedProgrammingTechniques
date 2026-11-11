namespace NotificationSystem.Contracts.Notifications.Response;

public sealed record NotificationResponse(
    Guid Id,
    string Recipient,
    string Channel,
    string Content,
    string TimeZone,
    string Priority,
    string Status,
    DateTimeOffset ScheduledAt,
    DateTimeOffset DeliverAt,
    int Attempts,
    DateTimeOffset CreatedAt,
    DateTimeOffset? SentAt);
