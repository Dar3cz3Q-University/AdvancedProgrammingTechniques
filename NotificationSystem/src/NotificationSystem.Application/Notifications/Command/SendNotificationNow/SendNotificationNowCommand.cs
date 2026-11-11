using ErrorOr;
using MediatR;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Application.Notifications.Command.SendNotificationNow;

public sealed record SendNotificationNowCommand(Guid Id) : IRequest<ErrorOr<Notification>>;
