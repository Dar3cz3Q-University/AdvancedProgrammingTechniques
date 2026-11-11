using DotNetEnv;
using NotificationSystem.Application;

Env.NoClobber().TraversePath().Load();

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplication();

var host = builder.Build();

host.Run();
