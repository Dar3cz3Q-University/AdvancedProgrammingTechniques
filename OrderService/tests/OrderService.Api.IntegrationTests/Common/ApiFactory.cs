using System.Globalization;
using MassTransit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;

[assembly: AssemblyFixture(typeof(OrderService.Api.IntegrationTests.Common.ApiFactory))]

namespace OrderService.Api.IntegrationTests.Common;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18-alpine").Build();
    private readonly RabbitMqContainer _rabbitMq = new RabbitMqBuilder("rabbitmq:4.4-management-alpine").Build();

    public CartEventsPublisher CartEvents { get; private set; } = null!;

    public NotificationSystemStub NotificationSystem { get; } = new();

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(_postgres.StartAsync(), _rabbitMq.StartAsync());

        // Start the app (and its migrations) once, before test classes running in parallel create clients:
        // WebApplicationFactory starts the server lazily and not thread-safely.
        _ = Services;

        CartEvents = new CartEventsPublisher(new Uri(_rabbitMq.GetConnectionString()));
        await CartEvents.StartAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await CartEvents.DisposeAsync();
        await base.DisposeAsync();
        NotificationSystem.Dispose();
        await _rabbitMq.DisposeAsync();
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

        var rabbitMq = new Uri(_rabbitMq.GetConnectionString());
        var rabbitMqCredentials = rabbitMq.UserInfo.Split(':');

        builder.UseSetting("RABBITMQ_HOST", rabbitMq.Host);
        builder.UseSetting("RABBITMQ_PORT", rabbitMq.Port.ToString(CultureInfo.InvariantCulture));
        builder.UseSetting("RABBITMQ_VHOST", "/");
        builder.UseSetting("RABBITMQ_USER", Uri.UnescapeDataString(rabbitMqCredentials[0]));
        builder.UseSetting("RABBITMQ_PASSWORD", Uri.UnescapeDataString(rabbitMqCredentials[1]));

        builder.UseSetting("NOTIFICATIONS_HOST", "localhost");
        builder.UseSetting("NOTIFICATIONS_PORT", NotificationSystem.Port.ToString(CultureInfo.InvariantCulture));

        // The order queue must be bound before tests publish, or RabbitMQ drops their messages.
        builder.ConfigureTestServices(services =>
            services.Configure<MassTransitHostOptions>(options => options.WaitUntilStarted = true));
    }
}
