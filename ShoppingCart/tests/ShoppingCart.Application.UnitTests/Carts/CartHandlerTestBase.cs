using ShoppingCart.Application.UnitTests.Common.Fakes;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.UnitTests.Carts;

public abstract class CartHandlerTestBase
{
    protected static DateTimeOffset Now { get; } = new(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

    protected CartHandlerTestBase()
    {
        Reservations = new FakeProductReservations(Log);
        Events = new FakeCartEvents(Log);
        UnitOfWork = new FakeUnitOfWork(Log);
    }

    protected Guid UserId { get; } = Guid.NewGuid();

    protected CallLog Log { get; } = new();

    protected FakeCartRepository Carts { get; } = new();

    protected FakeProductCatalog Catalog { get; } = new();

    protected FakeProductReservations Reservations { get; }

    protected FakeCartEvents Events { get; }

    protected FakeUnitOfWork UnitOfWork { get; }

    protected FixedTimeProvider Time { get; } = new(Now);

    protected static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    protected Cart StoredCart(params (Guid ProductId, int Quantity)[] items)
    {
        var cart = Cart.Create(UserId, Now);

        foreach (var (productId, quantity) in items)
        {
            cart.AddItem(productId, "Keyboard", 49.99m, quantity, Now);
        }

        Carts.Add(cart);

        return cart;
    }
}
