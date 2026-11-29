using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using ProductService.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(ProductService.Api.IntegrationTests.Common.ApiFactory))]

namespace ProductService.Api.IntegrationTests.Common;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18-alpine").Build();

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();

        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connection = new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString());

        builder.UseSetting("POSTGRES_HOST", connection.Host);
        builder.UseSetting("POSTGRES_PORT", connection.Port.ToString(System.Globalization.CultureInfo.InvariantCulture));
        builder.UseSetting("POSTGRES_DB", connection.Database);
        builder.UseSetting("POSTGRES_USER", connection.Username);
        builder.UseSetting("POSTGRES_PASSWORD", connection.Password);
    }
}
