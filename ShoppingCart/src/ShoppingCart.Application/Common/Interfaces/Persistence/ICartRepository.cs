using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Application.Common.Interfaces.Persistence;

public interface ICartRepository
{
    // Returns null also when the cart belongs to another user, so users can't see or change each other's carts.
    Task<Cart?> GetOfUserAsync(CartId id, Guid userId, CancellationToken cancellationToken);

    Task<Cart?> GetByIdAsync(CartId id, CancellationToken cancellationToken);

    // Open carts not changed since the given moment, and expired carts whose cleanup hasn't finished yet.
    Task<IReadOnlyList<CartId>> ListToExpireIdsAsync(DateTimeOffset unchangedSince, CancellationToken cancellationToken);

    void Add(Cart cart);

    void Remove(Cart cart);
}
