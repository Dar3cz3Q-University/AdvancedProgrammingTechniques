using ErrorOr;
using FluentValidation;
using MediatR;

namespace AdvancedApp.Application.Common;

public sealed class ValidationBehavior<TRequest, TResponse>(IValidator<TRequest>? validator = null)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IErrorOr
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (validator is null)
        {
            return await next(cancellationToken);
        }

        var result = await validator.ValidateAsync(request, cancellationToken);

        if (result.IsValid)
        {
            return await next(cancellationToken);
        }

        var errors = result.Errors
            .ConvertAll(failure => Error.Validation(failure.PropertyName, failure.ErrorMessage));

        return (dynamic)errors;
    }
}
