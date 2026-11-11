using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Infrastructure.Messaging;

public static class MessagePriority
{
    public const byte Max = 9;

    public static byte For(NotificationPriority priority) => priority == NotificationPriority.High ? Max : (byte)0;
}
