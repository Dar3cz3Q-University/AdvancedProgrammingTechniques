using Microsoft.Extensions.DependencyInjection;
using Shared.Application;

namespace AdvancedApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddApplicationDefaults(typeof(DependencyInjection).Assembly);
}
