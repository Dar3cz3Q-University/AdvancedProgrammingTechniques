using System.Globalization;
using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(ShoppingCart.Api.IntegrationTests.Common.ApiFactory))]

namespace ShoppingCart.Api.IntegrationTests.Common;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18-alpine").Build();

    public ProductServiceStub ProductService { get; } = new();

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync();

        // Start the app (and its migrations) once, before test classes running in parallel create clients:
        // WebApplicationFactory starts the server lazily and not thread-safely.
        _ = Services;
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        ProductService.Dispose();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var postgres = new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString());

        builder.UseSetting("POSTGRES_HOST", postgres.Host);
        builder.UseSetting("POSTGRES_PORT", postgres.Port.ToString(CultureInfo.InvariantCulture));
        builder.UseSetting("POSTGRES_DB", postgres.Database);
        builder.UseSetting("POSTGRES_USER", postgres.Username);
        builder.UseSetting("POSTGRES_PASSWORD", postgres.Password);

        builder.UseSetting("PRODUCTS_HOST", "localhost");
        builder.UseSetting("PRODUCTS_PORT", ProductService.Port.ToString(CultureInfo.InvariantCulture));

        // Without the Hangfire server, jobs are only stored, never run, so they can't change carts behind
        // a test's back. Tests that need a job run it explicitly.
        builder.ConfigureTestServices(services =>
        {
            var hangfireServer = services.Single(descriptor =>
                descriptor.ServiceType == typeof(IHostedService)
                && descriptor.ImplementationFactory?.Method.ReturnType == typeof(BackgroundJobServerHostedService));

            services.Remove(hangfireServer);
        });
    }
}
