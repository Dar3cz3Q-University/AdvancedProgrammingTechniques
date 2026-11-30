using ErrorOr;
using ShoppingCart.Application.Common.Interfaces.Products;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Application.UnitTests.Common.Fakes;

public sealed class FakeProductReservations(CallLog log) : IProductReservations
{
    public Error? SetQuantityError { get; set; }

    public bool ReleaseFails { get; set; }

    public Task<ErrorOr<Success>> SetQuantityAsync(CartId cartId, Guid productId, int quantity, CancellationToken cancellationToken)
    {
        log.Add($"reserve {quantity}");

        return Task.FromResult<ErrorOr<Success>>(SetQuantityError is { } error ? error : Result.Success);
    }

    public Task ConfirmAsync(CartId cartId, CancellationToken cancellationToken)
    {
        log.Add("confirm");

        return Task.CompletedTask;
    }

    public Task ReleaseAsync(CartId cartId, CancellationToken cancellationToken)
    {
        log.Add("release");

        return ReleaseFails
            ? throw new HttpRequestException("The product service is unavailable.")
            : Task.CompletedTask;
    }
}
