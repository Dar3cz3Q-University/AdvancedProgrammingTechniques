using MassTransit;
using NotificationSystem.Application.Common.Interfaces.Messaging;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Infrastructure.Messaging;

internal sealed class NotificationQueue(IPublishEndpoint publishEndpoint) : INotificationQueue
{
    public Task EnqueueAsync(Notification notification, CancellationToken cancellationToken)
    {
        var priority = MessagePriority.For(notification.Priority);

        return notification.Channel switch
        {
            NotificationChannel.Email => publishEndpoint.Publish(
                new SendEmailNotification(notification.Id.Value),
                context => context.SetPriority(priority),
                cancellationToken),
            NotificationChannel.Push => publishEndpoint.Publish(
                new SendPushNotification(notification.Id.Value),
                context => context.SetPriority(priority),
                cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(notification), notification.Channel, "Unknown channel."),
        };
    }
}
