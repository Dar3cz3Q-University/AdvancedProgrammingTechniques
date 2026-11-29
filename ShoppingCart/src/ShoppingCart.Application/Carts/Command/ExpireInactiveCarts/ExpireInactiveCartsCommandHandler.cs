using MediatR;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Application.Common.Interfaces.Scheduling;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.Carts.Command.ExpireInactiveCarts;

// Each cart expires in its own job, so one that fails (e.g. the product service is down) is retried
// on its own without holding up the others.
public sealed class ExpireInactiveCartsCommandHandler(
    ICartRepository carts,
    ICartExpirationQueue expirations,
    TimeProvider timeProvider) : IRequestHandler<ExpireInactiveCartsCommand, int>
{
    public async Task<int> Handle(ExpireInactiveCartsCommand request, CancellationToken cancellationToken)
    {
        var ids = await carts.ListToExpireIdsAsync(
            timeProvider.GetUtcNow() - Cart.InactivityTimeout,
            cancellationToken);

        foreach (var id in ids)
        {
            expirations.Enqueue(id);
        }

        return ids.Count;
    }
}
