using DotNetEnv;
using Hangfire;
using NotificationSystem.Api.Common.Mapping;
using NotificationSystem.Application;
using NotificationSystem.Infrastructure;
using Shared.Api;
using Shared.Observability;

Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("notificationsystem-api");
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScheduling(builder.Configuration);
builder.Services.AddMessaging(builder.Configuration);
builder.Services.AddMappings();
builder.Services.AddApiDefaults();

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();
app.Services.UseScheduling();

if (app.Environment.IsDevelopment())
{
    app.UseHangfireDashboard(options: new DashboardOptions { Authorization = [] });
}

app.UseApiDefaults("NotificationSystem API");

app.Run();
