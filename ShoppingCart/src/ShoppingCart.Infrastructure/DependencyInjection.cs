using System.Globalization;
using EntityFramework.Exceptions.PostgreSQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Refit;
using Shared.Application.Persistence;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Application.Common.Interfaces.Products;
using ShoppingCart.Infrastructure.Persistence;
using ShoppingCart.Infrastructure.Persistence.Repositories;
using ShoppingCart.Infrastructure.Products;

namespace ShoppingCart.Infrastructure;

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

        services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(connectionString)
            .UseExceptionProcessor());
        services.AddScoped<IUnitOfWork>(serviceProvider => serviceProvider.GetRequiredService<AppDbContext>());
        services.AddScoped<ICartRepository, CartRepository>();

        services.AddRefitGeneratedClient<IProductsApi>()
            .ConfigureHttpClient(client => client.BaseAddress = new Uri(
                $"http://{GetRequired(configuration, "PRODUCTS_HOST")}:{GetRequired(configuration, "PRODUCTS_PORT")}/"));
        services.AddScoped<IProductCatalog, ProductCatalog>();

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
