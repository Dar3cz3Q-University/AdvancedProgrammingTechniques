using NotificationSystem.Contracts.Notifications.Request;
using NotificationSystem.Contracts.Notifications.Response;
using Refit;

namespace OrderService.Infrastructure.Notifications;

internal interface INotificationsApi
{
    [Post("/api/v1/notifications")]
    Task<IApiResponse<NotificationResponse>> CreateAsync(
        [Body] CreateNotificationRequest request,
        CancellationToken cancellationToken);

    [Post("/api/v1/notifications/{id}/send-now")]
    Task<IApiResponse> SendNowAsync(Guid id, CancellationToken cancellationToken);
}
