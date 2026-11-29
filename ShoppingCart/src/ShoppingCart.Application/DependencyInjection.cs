using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application;
using ShoppingCart.Application.Common.Concurrency;

namespace ShoppingCart.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddApplicationDefaults(typeof(DependencyInjection).Assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ConcurrencyRetryBehavior<,>));
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
