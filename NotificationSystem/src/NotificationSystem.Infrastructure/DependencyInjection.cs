using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using NotificationSystem.Application.Common.Interfaces.Persistence;
using NotificationSystem.Infrastructure.Persistence;
using NotificationSystem.Infrastructure.Persistence.Repositories;
using Shared.Application.Persistence;

namespace NotificationSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = new NpgsqlConnectionStringBuilder
        {
            Host = GetRequired(configuration, "POSTGRES_HOST"),
            Port = int.Parse(GetRequired(configuration, "POSTGRES_PORT"), CultureInfo.InvariantCulture),
            Database = GetRequired(configuration, "POSTGRES_DB"),
            Username = GetRequired(configuration, "POSTGRES_USER"),
            Password = GetRequired(configuration, "POSTGRES_PASSWORD"),
        }.ConnectionString;

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());
        services.AddScoped<INotificationRepository, NotificationRepository>();

        return services;
    }

    private static string GetRequired(IConfiguration configuration, string key)
    {
        var value = configuration[key];

        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException($"Configuration value '{key}' is not set.")
            : value;
    }
}
