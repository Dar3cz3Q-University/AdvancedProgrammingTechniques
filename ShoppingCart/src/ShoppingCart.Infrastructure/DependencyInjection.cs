using System.Globalization;
using EntityFramework.Exceptions.PostgreSQL;
using Hangfire;
using Hangfire.PostgreSql;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using OpenTelemetry.Trace;
using Refit;
using Shared.Application.Persistence;
using ShoppingCart.Application.Common.Interfaces.Messaging;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Application.Common.Interfaces.Products;
using ShoppingCart.Application.Common.Interfaces.Scheduling;
using ShoppingCart.Infrastructure.Messaging;
using ShoppingCart.Infrastructure.Persistence;
using ShoppingCart.Infrastructure.Persistence.Repositories;
using ShoppingCart.Infrastructure.Products;
using ShoppingCart.Infrastructure.Scheduling;

namespace ShoppingCart.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(GetConnectionString(configuration))
            .UseExceptionProcessor());
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());
        services.AddScoped<ICartRepository, CartRepository>();

        var productServiceAddress = new Uri(
            $"http://{GetRequired(configuration, "PRODUCTS_HOST")}:{GetRequired(configuration, "PRODUCTS_PORT")}/");
        services.AddRefitGeneratedClient<IProductsApi>()
            .ConfigureHttpClient(client => client.BaseAddress = productServiceAddress);
        services.AddRefitGeneratedClient<IReservationsApi>()
            .ConfigureHttpClient(client => client.BaseAddress = productServiceAddress);
        services.AddScoped<IProductCatalog, ProductCatalog>();
        services.AddScoped<IProductReservations, ProductReservations>();

        return services;
    }

    public static IServiceCollection AddScheduling(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = GetConnectionString(configuration);

        services.AddHangfire(hangfire => hangfire
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString)));
        services.AddHangfireServer();
        services.AddOpenTelemetry().WithTracing(tracing => tracing.AddHangfireInstrumentation());
        services.AddScoped<ICartExpirationQueue, HangfireCartExpirationQueue>();

        return services;
    }

    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransit(bus =>
        {
            bus.AddEntityFrameworkOutbox<AppDbContext>(outbox =>
            {
                outbox.UsePostgres();
                outbox.UseBusOutbox();
            });

            bus.UsingRabbitMq((_, rabbit) => rabbit.Host(
                GetRequired(configuration, "RABBITMQ_HOST"),
                ushort.Parse(GetRequired(configuration, "RABBITMQ_PORT"), CultureInfo.InvariantCulture),
                GetRequired(configuration, "RABBITMQ_VHOST"),
                host =>
                {
                    host.Username(GetRequired(configuration, "RABBITMQ_USER"));
                    host.Password(GetRequired(configuration, "RABBITMQ_PASSWORD"));
                }));
        });
        services.AddScoped<ICartEvents, CartEvents>();

        return services;
    }

    public static IServiceProvider UseScheduling(this IServiceProvider serviceProvider)
    {
        serviceProvider.GetRequiredService<IRecurringJobManager>().AddOrUpdate<ExpireInactiveCartsJob>(
            ExpireInactiveCartsJob.Id,
            job => job.ExecuteAsync(CancellationToken.None),
            Cron.Minutely());

        return serviceProvider;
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
