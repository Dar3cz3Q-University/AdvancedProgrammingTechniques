using DotNetEnv;
using ProductService.Api.Common.Mapping;
using ProductService.Application;
using ProductService.Infrastructure;
using Shared.Api;
using Shared.Observability;

Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("productservice-api");
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMappings();
builder.Services.AddApiDefaults();

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();

app.UseApiDefaults("ProductService API");

app.Run();
