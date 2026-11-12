using ErrorOr;
using MediatR;

namespace NotificationSystem.Application.Notifications.Command.DeliverNotification;

public sealed record DeliverNotificationCommand(Guid Id) : IRequest<ErrorOr<Success>>;
