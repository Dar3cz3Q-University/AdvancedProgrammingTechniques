using NotificationSystem.Application.Common.Interfaces.Delivery;
using NotificationSystem.Domain.Notifications;

namespace NotificationSystem.Infrastructure.Delivery;

internal sealed class PushNotificationSender(HttpClient httpClient) : INotificationSender
{
    public NotificationChannel Channel => NotificationChannel.Push;

    public async Task SendAsync(Notification notification, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(notification.Recipient, UriKind.Relative))
        {
            Content = new StringContent(notification.Content),
        };
        request.Headers.Add("Priority", notification.Priority == NotificationPriority.High ? "high" : "default");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
