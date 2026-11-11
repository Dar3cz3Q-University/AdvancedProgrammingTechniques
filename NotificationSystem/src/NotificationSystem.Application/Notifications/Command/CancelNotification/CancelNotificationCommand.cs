using ErrorOr;
using MediatR;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Application.Notifications.Command.CancelNotification;

public sealed record CancelNotificationCommand(Guid Id) : IRequest<ErrorOr<Notification>>;
