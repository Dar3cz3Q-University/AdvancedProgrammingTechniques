using DotNetEnv;
using NotificationSystem.Application;
using Shared.Api;

Env.NoClobber().TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddApiDefaults();

var app = builder.Build();

app.UseApiDefaults("NotificationSystem API");

app.Run();
