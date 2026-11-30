using System.Globalization;
using EntityFramework.Exceptions.PostgreSQL;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using OrderService.Application.Common.Interfaces.Notifications;
using OrderService.Application.Common.Interfaces.Persistence;
using OrderService.Infrastructure.Messaging.Consumers;
using OrderService.Infrastructure.Notifications;
using OrderService.Infrastructure.Persistence;
using OrderService.Infrastructure.Persistence.Repositories;
using Refit;
using Shared.Application.Persistence;

namespace OrderService.Infrastructure;

public static class DependencyInjection
{
    private const string _cartCheckedOutQueue = "order-service-cart-checked-out";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(GetConnectionString(configuration))
            .UseExceptionProcessor());
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());
        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddRefitGeneratedClient<INotificationsApi>()
            .ConfigureHttpClient(client => client.BaseAddress = new Uri(
                $"http://{GetRequired(configuration, "NOTIFICATIONS_HOST")}:{GetRequired(configuration, "NOTIFICATIONS_PORT")}/"));
        services.AddScoped<ICustomerNotifications, CustomerNotifications>();

        return services;
    }

    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransit(bus =>
        {
            bus.AddConsumer<CartCheckedOutConsumer>();

            bus.UsingRabbitMq((context, rabbit) =>
            {
                rabbit.Host(
                    GetRequired(configuration, "RABBITMQ_HOST"),
                    ushort.Parse(GetRequired(configuration, "RABBITMQ_PORT"), CultureInfo.InvariantCulture),
                    GetRequired(configuration, "RABBITMQ_VHOST"),
                    host =>
                    {
                        host.Username(GetRequired(configuration, "RABBITMQ_USER"));
                        host.Password(GetRequired(configuration, "RABBITMQ_PASSWORD"));
                    });

                // A durable queue of its own: checkouts wait in it while the order service is down.
                rabbit.ReceiveEndpoint(_cartCheckedOutQueue, endpoint =>
                {
                    endpoint.UseMessageRetry(retry => retry.Interval(5, TimeSpan.FromSeconds(5)));
                    endpoint.ConfigureConsumer<CartCheckedOutConsumer>(context);
                });
            });
        });

        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    private static string GetConnectionString(IConfiguration configuration) => new NpgsqlConnectionStringBuilder
    {
        Host = GetRequired(configuration, "POSTGRES_HOST"),
        Port = int.Parse(GetRequired(configuration, "POSTGRES_PORT"), CultureInfo.InvariantCulture),
        Database = GetRequired(configuration, "POSTGRES_DB"),
        Username = GetRequired(configuration, "POSTGRES_USER"),
        Password = GetRequired(configuration, "POSTGRES_PASSWORD"),
    }.ConnectionString;

    private static string GetRequired(IConfiguration configuration, string key)
    {
        var value = configuration[key];

        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException($"Configuration value '{key}' is not set.")
            : value;
    }
}
