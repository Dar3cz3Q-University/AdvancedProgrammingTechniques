using MassTransit;

namespace NotificationSystem.Infrastructure.Messaging;

public static class ChannelQueues
{
    public const string Email = "notifications-email";
    public const string Push = "notifications-push";

    public static void Configure(IRabbitMqQueueConfigurator queue) =>
        queue.SetQueueArgument("x-max-priority", (int)MessagePriority.Max);
}
