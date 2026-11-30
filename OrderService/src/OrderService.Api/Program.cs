using DotNetEnv;
using OrderService.Api.Common.Mapping;
using OrderService.Application;
using OrderService.Infrastructure;
using Shared.Api;
using Shared.Observability;

Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("orderservice-api");
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMessaging(builder.Configuration);
builder.Services.AddMappings();
builder.Services.AddApiDefaults();

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();

app.UseApiDefaults("OrderService API");

app.Run();
