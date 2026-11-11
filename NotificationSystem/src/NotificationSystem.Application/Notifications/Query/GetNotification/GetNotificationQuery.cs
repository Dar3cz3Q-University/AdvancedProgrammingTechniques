using ErrorOr;
using MediatR;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Application.Notifications.Query.GetNotification;

public sealed record GetNotificationQuery(Guid Id) : IRequest<ErrorOr<Notification>>;
