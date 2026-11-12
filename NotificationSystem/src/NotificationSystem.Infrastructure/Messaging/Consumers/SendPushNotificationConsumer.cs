using MassTransit;
using MediatR;
using NotificationSystem.Application.Notifications.Command.DeliverNotification;

namespace NotificationSystem.Infrastructure.Messaging.Consumers;

public sealed class SendPushNotificationConsumer(ISender sender) : IConsumer<SendPushNotification>
{
    public Task Consume(ConsumeContext<SendPushNotification> context) =>
        sender.Send(new DeliverNotificationCommand(context.Message.NotificationId), context.CancellationToken);
}
