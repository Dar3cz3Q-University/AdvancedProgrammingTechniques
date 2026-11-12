using System.Globalization;
using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Infrastructure.Persistence;
using AdvancedApp.Infrastructure.Persistence.Interceptors;
using AdvancedApp.Infrastructure.Persistence.Repositories;
using EntityFramework.Exceptions.PostgreSQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Shared.Application.Persistence;

namespace AdvancedApp.Infrastructure;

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

        services.AddSingleton<ProductHistoryInterceptor>();
        services.AddDbContext<AppDbContext>((serviceProvider, options) => options
            .UseNpgsql(connectionString)
            .UseExceptionProcessor()
            .AddInterceptors(serviceProvider.GetRequiredService<ProductHistoryInterceptor>()));
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IForbiddenPhraseRepository, ForbiddenPhraseRepository>();

        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    private static string GetRequired(IConfiguration configuration, string key)
    {
        var value = configuration[key];

        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException($"Configuration value '{key}' is not set.")
            : value;
    }
}
