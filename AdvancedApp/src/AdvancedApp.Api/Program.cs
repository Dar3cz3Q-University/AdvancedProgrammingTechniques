using AdvancedApp.Api.Common.Mapping;
using AdvancedApp.Application;
using AdvancedApp.Infrastructure;
using DotNetEnv;
using Shared.Api;
using Shared.Observability;

Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("advancedapp-api");
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMappings();
builder.Services.AddApiDefaults();

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();

app.UseApiDefaults("AdvancedApp API");

app.Run();
