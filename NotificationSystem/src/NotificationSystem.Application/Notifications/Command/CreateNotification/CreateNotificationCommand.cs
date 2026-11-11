using ErrorOr;
using MediatR;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Application.Notifications.Command.CreateNotification;

public sealed record CreateNotificationCommand(
    string Recipient,
    string Channel,
    string Content,
    string TimeZone,
    string Priority,
    DateTimeOffset ScheduledAt) : IRequest<ErrorOr<Notification>>;
