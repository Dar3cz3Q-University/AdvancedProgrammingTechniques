using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using NotificationSystem.Application.Common.Interfaces.Delivery;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Infrastructure.Delivery;

internal sealed class EmailNotificationSender(SmtpSettings settings) : INotificationSender
{
    public NotificationChannel Channel => NotificationChannel.Email;

    public async Task SendAsync(Notification notification, CancellationToken cancellationToken)
    {
        using var message = new MimeMessage();
        message.MessageId = $"{notification.Id.Value}@notificationsystem.local";
        message.From.Add(MailboxAddress.Parse(settings.From));
        message.To.Add(MailboxAddress.Parse(notification.Recipient));
        message.Subject = "Notification";
        message.Body = new TextPart(TextFormat.Plain) { Text = notification.Content };

        using var client = new SmtpClient();
        await client.ConnectAsync(settings.Host, settings.Port, SecureSocketOptions.None, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }
}
