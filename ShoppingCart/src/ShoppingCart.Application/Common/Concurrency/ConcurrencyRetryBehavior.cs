using ErrorOr;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.Exceptions;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.Common.Concurrency;

/// <summary>
/// Makes sure no change of a cart is lost when the user changes it on several devices at the same time.
/// <list type="number">
/// <item>Every change of a cart, its items included, updates the cart row (<c>UpdatedAt</c>), and the row is
/// saved only if its version (PostgreSQL's <c>xmin</c>) is still the one that was read. So of two concurrent
/// changes, only the first is saved; the other's whole <c>SaveChanges</c> fails and is rolled back. When both
/// add a product not yet in the cart, the other can also fail on the cart item's primary key.</item>
/// <item>This behavior then runs the failed command again in a new DI scope, i.e. with a new DbContext, so it
/// reads the cart as saved by the first change and applies its own change on top of it.</item>
/// <item>Only if the cart keeps changing for <see cref="_maxAttempts"/> attempts is the command rejected with
/// <c>Cart.ConcurrentModification</c>, so the client knows the change wasn't made.</item>
/// </list>
/// </summary>
public sealed class ConcurrencyRetryBehavior<TRequest, TResponse>(IServiceScopeFactory scopeFactory)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, IRetriedOnConcurrencyConflict
    where TResponse : IErrorOr
{
    private const int _maxAttempts = 5;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= _maxAttempts; attempt++)
        {
            try
            {
                return attempt == 1
                    ? await next(cancellationToken)
                    : await HandleInNewScopeAsync(request, cancellationToken);
            }
            catch (Exception exception) when (exception is ConcurrencyConflictException or UniqueConstraintViolationException)
            {
            }
        }

        return (dynamic)Errors.Cart.ConcurrentModification;
    }

    private async Task<TResponse> HandleInNewScopeAsync(TRequest request, CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();

        return await handler.Handle(request, cancellationToken);
    }
}
