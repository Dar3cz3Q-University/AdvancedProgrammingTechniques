using ErrorOr;
using MediatR;

namespace NotificationSystem.Application.Notifications.Command.DispatchNotification;

public sealed record DispatchNotificationCommand(Guid Id) : IRequest<ErrorOr<Success>>;
