using Microsoft.EntityFrameworkCore;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Infrastructure.Persistence.Repositories;

internal sealed class CartRepository(AppDbContext context) : ICartRepository
{
    public Task<Cart?> GetOfUserAsync(CartId id, Guid userId, CancellationToken cancellationToken) =>
        context.Carts.FirstOrDefaultAsync(cart => cart.Id == id && cart.UserId == userId, cancellationToken);

    public void Add(Cart cart) => context.Carts.Add(cart);
}
