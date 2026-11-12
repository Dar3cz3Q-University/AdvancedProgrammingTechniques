using Microsoft.Extensions.DependencyInjection;
using NotificationSystem.Application.Notifications.Command.DeliverNotification;
using Shared.Application;

namespace NotificationSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddApplicationDefaults(typeof(DependencyInjection).Assembly);
        services.AddSingleton(TimeProvider.System);

        return services;
    }

    public static IServiceCollection AddDeliveryApplication(this IServiceCollection services)
    {
        services.AddApplicationDefaults(
            typeof(DependencyInjection).Assembly,
            type => type == typeof(DeliverNotificationCommandHandler));
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
