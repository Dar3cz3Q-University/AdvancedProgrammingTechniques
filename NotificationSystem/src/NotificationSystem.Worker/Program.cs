using DotNetEnv;
using NotificationSystem.Application;
using NotificationSystem.Infrastructure;
using Shared.Observability;

Env.NoClobber().TraversePath().Load();

var builder = Host.CreateApplicationBuilder(args);

builder.AddObservability($"notificationsystem-{builder.Configuration["NOTIFICATION_CHANNEL"]?.ToLowerInvariant()}-worker");
builder.Services.AddDeliveryApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddChannelWorker(builder.Configuration);

var host = builder.Build();

host.Run();
