using OrderService.Api.IntegrationTests.Clients;
using OrderService.Contracts.Orders.Response;
using Refit;
using ShoppingCart.Contracts.Carts.Events;

namespace OrderService.Api.IntegrationTests.Common;

public abstract class ApiTestBase(ApiFactory factory)
{
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(30);

    protected ApiFactory Factory { get; } = factory;

    protected IOrdersApi Orders { get; } = RestService.For<IOrdersApi>(factory.CreateClient());

    protected CartEventsPublisher CartEvents { get; } = factory.CartEvents;

    protected NotificationSystemStub NotificationSystem { get; } = factory.NotificationSystem;

    // Each test acts as its own user, so tests running in parallel never see each other's orders.
    protected Guid UserId { get; } = Guid.NewGuid();

    // Whole seconds, so the value survives PostgreSQL's microsecond precision unchanged.
    protected static DateTimeOffset CheckedOutAt(int minute) => new(2026, 11, 30, 12, minute, 0, TimeSpan.Zero);

    protected CartCheckedOut CheckedOutCart(DateTimeOffset? checkedOutAt = null) => new(
        Guid.NewGuid(),
        UserId,
        [
            new CartCheckedOutItem(Guid.NewGuid(), "Keyboard", 100m, 1, 100m),
            new CartCheckedOutItem(Guid.NewGuid(), "Mouse", 25.50m, 2, 51m),
        ],
        151m,
        checkedOutAt ?? CheckedOutAt(0));

    // Orders are placed asynchronously, so a test waits until the order of the cart shows up.
    protected Task<OrderResponse> WaitForOrderAsync(Guid cartId) => WaitForOrderAsync(cartId, _ => true);

    protected Task<OrderResponse> WaitForNotifiedOrderAsync(Guid cartId) =>
        WaitForOrderAsync(cartId, order => order.CustomerNotifiedAt is not null);

    private async Task<OrderResponse> WaitForOrderAsync(Guid cartId, Func<OrderResponse, bool> condition)
    {
        using var timeout = new CancellationTokenSource(_timeout);

        while (true)
        {
            var order = (await Orders.ListAsync(UserId)).Content!.FirstOrDefault(order => order.CartId == cartId && condition(order));

            if (order is not null)
            {
                return order;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(100), timeout.Token);
        }
    }
}
