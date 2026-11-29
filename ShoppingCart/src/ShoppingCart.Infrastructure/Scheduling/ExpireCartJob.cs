using MediatR;
using ShoppingCart.Application.Carts.Command.ExpireCart;

namespace ShoppingCart.Infrastructure.Scheduling;

public sealed class ExpireCartJob(ISender sender)
{
    public Task ExecuteAsync(Guid cartId, CancellationToken cancellationToken) =>
        sender.Send(new ExpireCartCommand(cartId), cancellationToken);
}
