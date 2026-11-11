using System.ComponentModel.DataAnnotations;

namespace NotificationSystem.Contracts.Notifications.Request;

public sealed record CreateNotificationRequest(
    [Required] string Recipient,
    [Required] string Channel,
    [Required] string Content,
    [Required] string TimeZone,
    [Required] string Priority,
    [Required] DateTimeOffset? ScheduledAt);
