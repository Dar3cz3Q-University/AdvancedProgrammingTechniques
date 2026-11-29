using ErrorOr;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Application.Common.Interfaces.Products;

// One reservation per cart in the product service; setting (not adding) quantities makes every call safe to repeat.
public interface IProductReservations
{
    Task<ErrorOr<Success>> SetQuantityAsync(CartId cartId, Guid productId, int quantity, CancellationToken cancellationToken);

    Task ConfirmAsync(CartId cartId, CancellationToken cancellationToken);

    Task ReleaseAsync(CartId cartId, CancellationToken cancellationToken);
}
