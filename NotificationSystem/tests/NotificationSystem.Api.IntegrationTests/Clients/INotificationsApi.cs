using NotificationSystem.Contracts.Notifications.Request;
using NotificationSystem.Contracts.Notifications.Response;
using Refit;

namespace NotificationSystem.Api.IntegrationTests.Clients;

public interface INotificationsApi
{
    [Get("/api/v1/notifications")]
    Task<IApiResponse<List<NotificationResponse>>> ListAsync();

    [Get("/api/v1/notifications/{id}")]
    Task<IApiResponse<NotificationResponse>> GetAsync(Guid id);

    [Post("/api/v1/notifications")]
    Task<IApiResponse<NotificationResponse>> CreateAsync([Body] CreateNotificationRequest request);

    [Post("/api/v1/notifications/{id}/send-now")]
    Task<IApiResponse<NotificationResponse>> SendNowAsync(Guid id);

    [Post("/api/v1/notifications/{id}/cancel")]
    Task<IApiResponse<NotificationResponse>> CancelAsync(Guid id);
}
