using MediatR;
using ShoppingCart.Application.Carts.Command.ExpireInactiveCarts;

namespace ShoppingCart.Infrastructure.Scheduling;

public sealed class ExpireInactiveCartsJob(ISender sender)
{
    public const string Id = "expire-inactive-carts";

    public Task ExecuteAsync(CancellationToken cancellationToken) =>
        sender.Send(new ExpireInactiveCartsCommand(), cancellationToken);
}
