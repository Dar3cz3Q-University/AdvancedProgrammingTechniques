using MediatR;

namespace NotificationSystem.Application.Notifications.Command.DispatchMissedNotifications;

public sealed record DispatchMissedNotificationsCommand : IRequest<int>;
