using DotNetEnv;
using NotificationSystem.Application;
using NotificationSystem.Infrastructure;

Env.NoClobber().TraversePath().Load();

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDeliveryApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddChannelWorker(builder.Configuration);

var host = builder.Build();

host.Run();
