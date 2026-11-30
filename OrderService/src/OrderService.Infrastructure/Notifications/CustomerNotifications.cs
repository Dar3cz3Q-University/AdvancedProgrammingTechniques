using System.Globalization;
using NotificationSystem.Contracts.Notifications.Request;
using OrderService.Application.Common.Interfaces.Notifications;
using OrderService.Domain.Orders;
using Refit;

namespace OrderService.Infrastructure.Notifications;

// The customer is notified by push on a topic equal to their user id. NotificationSystem would hold the
// notification back during quiet hours, so it is sent right away with send-now.
internal sealed class CustomerNotifications(INotificationsApi notificationsApi) : ICustomerNotifications
{
    private const string _timeZone = "UTC";

    public async Task NotifyOrderPlacedAsync(Order order, CancellationToken cancellationToken)
    {
        using var created = await notificationsApi.CreateAsync(
            new CreateNotificationRequest(
                order.UserId.ToString(),
                "Push",
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"Your order {order.Id.Value} has been placed. Total: {order.Total:0.00}."),
                _timeZone,
                "High",
                DateTime.SpecifyKind(order.PlacedAt.UtcDateTime, DateTimeKind.Unspecified)),
            cancellationToken);
        EnsureSuccess(created);

        using var sent = await notificationsApi.SendNowAsync(created.Content!.Id, cancellationToken);
        EnsureSuccess(sent);
    }

    private static void EnsureSuccess(IApiResponse response)
    {
        if (!response.IsSuccessful)
        {
            throw response.Error!;
        }
    }
}
