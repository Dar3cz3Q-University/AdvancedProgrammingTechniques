using System.Globalization;
using Hangfire;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using NotificationSystem.Application;
using NotificationSystem.Application.Common.Interfaces.Delivery;
using NotificationSystem.Domain.Notifications;
using NotificationSystem.Infrastructure;
using Npgsql;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;

[assembly: AssemblyFixture(typeof(NotificationSystem.Api.IntegrationTests.Common.ApiFactory))]

namespace NotificationSystem.Api.IntegrationTests.Common;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18-alpine").Build();
    private readonly RabbitMqContainer _rabbitMq = new RabbitMqBuilder("rabbitmq:4.4-management-alpine").Build();
    private readonly List<IHost> _workers = [];

    public FakeNotificationSender EmailSender { get; } = new(NotificationChannel.Email);

    public FakeNotificationSender PushSender { get; } = new(NotificationChannel.Push);

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(_postgres.StartAsync(), _rabbitMq.StartAsync());

        // Start the app (and its migrations) once, before test classes running in parallel create clients:
        // WebApplicationFactory starts the server lazily and not thread-safely.
        _ = Services;

        _workers.Add(await StartWorkerAsync(EmailSender));
        _workers.Add(await StartWorkerAsync(PushSender));
    }

    public override async ValueTask DisposeAsync()
    {
        foreach (var worker in _workers)
        {
            await worker.StopAsync();
            worker.Dispose();
        }

        await base.DisposeAsync();
        await _rabbitMq.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        foreach (var (key, value) in InfrastructureSettings())
        {
            builder.UseSetting(key, value);
        }

        // Without the Hangfire server, scheduled jobs are only stored, never run, so they can't change
        // notifications behind a test's back. Tests that need a job run it explicitly.
        builder.ConfigureTestServices(services =>
        {
            var hangfireServer = services.Single(descriptor =>
                descriptor.ServiceType == typeof(IHostedService)
                && descriptor.ImplementationFactory?.Method.ReturnType == typeof(BackgroundJobServerHostedService));

            services.Remove(hangfireServer);
        });
    }

    // Wired like NotificationSystem.Worker's Program, with the real SMTP/ntfy sender replaced by a fake.
    private async Task<IHost> StartWorkerAsync(FakeNotificationSender sender)
    {
        var builder = Host.CreateApplicationBuilder();

        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>(InfrastructureSettings())
        {
            ["NOTIFICATION_CHANNEL"] = sender.Channel.ToString(),
            ["SMTP_HOST"] = "localhost",
            ["SMTP_PORT"] = "25",
            ["SMTP_FROM"] = "tests@example.com",
            ["NTFY_HOST"] = "localhost",
            ["NTFY_PORT"] = "80",
        });
        builder.Services.AddDeliveryApplication();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddChannelWorker(builder.Configuration);
        builder.Services.RemoveAll<INotificationSender>();
        builder.Services.AddSingleton<INotificationSender>(sender);

        var worker = builder.Build();
        await worker.StartAsync();

        return worker;
    }

    private Dictionary<string, string?> InfrastructureSettings()
    {
        var postgres = new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString());
        var rabbitMq = new Uri(_rabbitMq.GetConnectionString());
        var rabbitMqCredentials = rabbitMq.UserInfo.Split(':');

        return new Dictionary<string, string?>
        {
            ["POSTGRES_HOST"] = postgres.Host,
            ["POSTGRES_PORT"] = postgres.Port.ToString(CultureInfo.InvariantCulture),
            ["POSTGRES_DB"] = postgres.Database,
            ["POSTGRES_USER"] = postgres.Username,
            ["POSTGRES_PASSWORD"] = postgres.Password,
            ["RABBITMQ_HOST"] = rabbitMq.Host,
            ["RABBITMQ_PORT"] = rabbitMq.Port.ToString(CultureInfo.InvariantCulture),
            ["RABBITMQ_VHOST"] = "/",
            ["RABBITMQ_USER"] = Uri.UnescapeDataString(rabbitMqCredentials[0]),
            ["RABBITMQ_PASSWORD"] = Uri.UnescapeDataString(rabbitMqCredentials[1]),
        };
    }
}
