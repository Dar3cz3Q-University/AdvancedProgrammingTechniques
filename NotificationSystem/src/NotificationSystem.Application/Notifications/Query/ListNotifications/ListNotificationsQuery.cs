using MediatR;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Application.Notifications.Query.ListNotifications;

public sealed record ListNotificationsQuery : IRequest<IReadOnlyList<Notification>>;
