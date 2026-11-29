using Microsoft.EntityFrameworkCore;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Infrastructure.Persistence.Repositories;

internal sealed class CartRepository(AppDbContext context) : ICartRepository
{
    public Task<Cart?> GetOfUserAsync(CartId id, Guid userId, CancellationToken cancellationToken) =>
        context.Carts.FirstOrDefaultAsync(cart => cart.Id == id && cart.UserId == userId, cancellationToken);

    public Task<Cart?> GetByIdAsync(CartId id, CancellationToken cancellationToken) =>
        context.Carts.FirstOrDefaultAsync(cart => cart.Id == id, cancellationToken);

    public async Task<IReadOnlyList<CartId>> ListToExpireIdsAsync(
        DateTimeOffset unchangedSince,
        CancellationToken cancellationToken) =>
        await context.Carts
            .Where(cart => (cart.Status == CartStatus.Open && cart.UpdatedAt <= unchangedSince)
                || cart.Status == CartStatus.Expired)
            .Select(cart => cart.Id)
            .ToListAsync(cancellationToken);

    public void Add(Cart cart) => context.Carts.Add(cart);

    public void Remove(Cart cart) => context.Carts.Remove(cart);
}
