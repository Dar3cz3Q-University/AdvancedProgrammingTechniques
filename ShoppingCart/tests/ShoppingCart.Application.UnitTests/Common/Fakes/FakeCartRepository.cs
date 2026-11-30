using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Application.UnitTests.Common.Fakes;

public sealed class FakeCartRepository : ICartRepository
{
    private readonly List<Cart> _stored = [];

    public List<CartId> ToExpire { get; } = [];

    public DateTimeOffset? RequestedUnchangedSince { get; private set; }

    public List<Cart> Removed { get; } = [];

    public Task<Cart?> GetOfUserAsync(CartId id, Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult(_stored.Find(cart => cart.Id == id && cart.UserId == userId));

    public Task<Cart?> GetByIdAsync(CartId id, CancellationToken cancellationToken) =>
        Task.FromResult(_stored.Find(cart => cart.Id == id));

    public Task<IReadOnlyList<CartId>> ListToExpireIdsAsync(DateTimeOffset unchangedSince, CancellationToken cancellationToken)
    {
        RequestedUnchangedSince = unchangedSince;

        return Task.FromResult<IReadOnlyList<CartId>>(ToExpire);
    }

    public void Add(Cart cart) => _stored.Add(cart);

    public void Remove(Cart cart)
    {
        _stored.Remove(cart);
        Removed.Add(cart);
    }
}
