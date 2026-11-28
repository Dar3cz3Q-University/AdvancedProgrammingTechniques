using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NotificationSystem.Api.IntegrationTests.Clients;
using NotificationSystem.Application.Notifications.Command.DispatchNotification;
using NotificationSystem.Contracts.Notifications.Response;
using Refit;

namespace NotificationSystem.Api.IntegrationTests.Common;

public abstract class ApiTestBase(ApiFactory factory)
{
    protected ApiFactory Factory { get; } = factory;

    protected INotificationsApi Notifications { get; } = RestService.For<INotificationsApi>(factory.CreateClient());

    // What the Hangfire job does at DeliverAt; the tests run without the Hangfire server.
    protected async Task DispatchAsync(Guid notificationId)
    {
        using var scope = Factory.Services.CreateScope();
        var result = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new DispatchNotificationCommand(notificationId));

        result.IsError.Should().BeFalse();
    }

    protected async Task<NotificationResponse> WaitForStatusAsync(Guid notificationId, string status)
    {
        // Long enough for a failed delivery to be retried twice (every 5 s).
        var timeout = TimeSpan.FromSeconds(30);
        var deadline = DateTime.UtcNow + timeout;
        NotificationResponse notification;

        do
        {
            notification = (await Notifications.GetAsync(notificationId)).Content!;

            if (notification.Status == status)
            {
                return notification;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(200));
        }
        while (DateTime.UtcNow < deadline);

        notification.Status.Should().Be(status, "the notification should reach that status within {0}", timeout);

        return notification;
    }
}
