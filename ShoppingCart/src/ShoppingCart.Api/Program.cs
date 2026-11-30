using DotNetEnv;
using Hangfire;
using Shared.Api;
using Shared.Observability;
using ShoppingCart.Api.Common.Mapping;
using ShoppingCart.Application;
using ShoppingCart.Infrastructure;

Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("shoppingcart-api");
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

app.UseApiDefaults("ShoppingCart API");

app.Run();
