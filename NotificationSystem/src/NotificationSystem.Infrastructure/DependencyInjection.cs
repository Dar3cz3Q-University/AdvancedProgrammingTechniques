using System.Globalization;
using Hangfire;
using Hangfire.PostgreSql;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NotificationSystem.Application.Common.Interfaces.Messaging;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Application.Common.Interfaces.Scheduling;
using NotificationSystem.Application.Common.Options;
using NotificationSystem.Infrastructure.Messaging;
using NotificationSystem.Infrastructure.Persistence;
using NotificationSystem.Infrastructure.Persistence.Repositories;
using NotificationSystem.Infrastructure.Scheduling;
using Npgsql;
using Shared.Application.Persistence;

namespace NotificationSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = GetConnectionString(configuration);

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());
        services.AddScoped<INotificationRepository, NotificationRepository>();

        return services;
    }

    public static IServiceCollection AddScheduling(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = GetConnectionString(configuration);

        services.AddOptions<SchedulingOptions>()
            .Bind(configuration.GetSection(SchedulingOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.MissedDispatchCron),
                $"Configuration value '{SchedulingOptions.SectionName}:{nameof(SchedulingOptions.MissedDispatchCron)}' is not set.")
            .Validate(
                options => options.MissedDispatchGracePeriod > TimeSpan.Zero,
                $"Configuration value '{SchedulingOptions.SectionName}:{nameof(SchedulingOptions.MissedDispatchGracePeriod)}' must be positive.")
            .ValidateOnStart();
        services.AddHangfire(hangfire => hangfire
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString)));
        services.AddHangfireServer();
        services.AddScoped<INotificationScheduler, HangfireNotificationScheduler>();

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

            bus.UsingRabbitMq((context, rabbit) =>
            {
                rabbit.Host(
                    GetRequired(configuration, "RABBITMQ_HOST"),
                    ushort.Parse(GetRequired(configuration, "RABBITMQ_PORT"), CultureInfo.InvariantCulture),
                    "/",
                    host =>
                    {
                        host.Username(GetRequired(configuration, "RABBITMQ_USER"));
                        host.Password(GetRequired(configuration, "RABBITMQ_PASSWORD"));
                    });
                rabbit.ConfigureEndpoints(context);
            });
        });
        services.AddScoped<INotificationQueue, NotificationQueue>();

        return services;
    }

    public static IServiceProvider UseScheduling(this IServiceProvider serviceProvider)
    {
        var options = serviceProvider.GetRequiredService<IOptions<SchedulingOptions>>().Value;

        serviceProvider.GetRequiredService<IRecurringJobManager>().AddOrUpdate<DispatchMissedNotificationsJob>(
            DispatchMissedNotificationsJob.Id,
            job => job.ExecuteAsync(CancellationToken.None),
            options.MissedDispatchCron);

        return serviceProvider;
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
