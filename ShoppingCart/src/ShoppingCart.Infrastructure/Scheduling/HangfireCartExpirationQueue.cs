using Hangfire;
using ShoppingCart.Application.Common.Interfaces.Scheduling;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Infrastructure.Scheduling;

internal sealed class HangfireCartExpirationQueue(IBackgroundJobClient jobs) : ICartExpirationQueue
{
    public void Enqueue(CartId id) =>
        jobs.Enqueue<ExpireCartJob>(job => job.ExecuteAsync(id.Value, CancellationToken.None));
}
