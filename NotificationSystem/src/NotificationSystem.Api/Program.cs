using DotNetEnv;
using NotificationSystem.Api.Common.Mapping;
using NotificationSystem.Application;
using NotificationSystem.Infrastructure;
using Shared.Api;

Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMappings();
builder.Services.AddApiDefaults();

var app = builder.Build();

app.UseApiDefaults("NotificationSystem API");

app.Run();
