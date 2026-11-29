using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.Behaviors;

namespace Shared.Application;

public static class ApplicationDefaults
{
    public static IServiceCollection AddApplicationDefaults(
        this IServiceCollection services,
        Assembly assembly,
        Func<Type, bool>? includeType = null)
    {
        var include = includeType ?? (_ => true);

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.TypeEvaluator = include;
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
            configuration.AddOpenBehavior(typeof(ConcurrencyRetryBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly, filter: result => include(result.ValidatorType));

        return services;
    }
}
