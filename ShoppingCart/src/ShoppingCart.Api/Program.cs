using DotNetEnv;
using Shared.Api;
using ShoppingCart.Api.Common.Mapping;
using Shared.Observability;
using ShoppingCart.Application;
using ShoppingCart.Infrastructure;

Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("shoppingcart-api");
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMappings();
builder.Services.AddApiDefaults();

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();

app.UseApiDefaults("ShoppingCart API");

app.Run();
