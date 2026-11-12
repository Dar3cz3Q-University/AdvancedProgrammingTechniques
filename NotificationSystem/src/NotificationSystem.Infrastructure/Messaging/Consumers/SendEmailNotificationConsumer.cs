using MassTransit;
using MediatR;
using NotificationSystem.Application.Notifications.Command.DeliverNotification;

namespace NotificationSystem.Infrastructure.Messaging.Consumers;

public sealed class SendEmailNotificationConsumer(ISender sender) : IConsumer<SendEmailNotification>
{
    public Task Consume(ConsumeContext<SendEmailNotification> context) =>
        sender.Send(new DeliverNotificationCommand(context.Message.NotificationId), context.CancellationToken);
}
