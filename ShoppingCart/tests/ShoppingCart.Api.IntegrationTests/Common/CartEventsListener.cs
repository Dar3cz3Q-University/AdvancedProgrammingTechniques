using System.Collections.Concurrent;
using MassTransit;
using ShoppingCart.Contracts.Carts.Events;

namespace ShoppingCart.Api.IntegrationTests.Common;

// A separate bus on the test RabbitMQ, so tests see what the API actually sent through the outbox and broker.
public sealed class CartEventsListener : IAsyncDisposable
{
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(15);

    private readonly ConcurrentQueue<CartCheckedOut> _checkedOut = new();
    private readonly IBusControl _bus;

    public CartEventsListener(Uri rabbitMq)
    {
        var credentials = rabbitMq.UserInfo.Split(':');

        _bus = Bus.Factory.CreateUsingRabbitMq(rabbit =>
        {
            rabbit.Host(rabbitMq, host =>
            {
                host.Username(Uri.UnescapeDataString(credentials[0]));
                host.Password(Uri.UnescapeDataString(credentials[1]));
            });
            rabbit.ReceiveEndpoint("shoppingcart-tests-cart-checked-out", endpoint =>
                endpoint.Handler<CartCheckedOut>(context =>
                {
                    _checkedOut.Enqueue(context.Message);

                    return Task.CompletedTask;
                }));
        });
    }

    public Task StartAsync() => _bus.StartAsync();

    public async Task<CartCheckedOut> WaitForCheckedOutAsync(Guid cartId)
    {
        using var timeout = new CancellationTokenSource(_timeout);

        while (true)
        {
            var message = _checkedOut.FirstOrDefault(message => message.CartId == cartId);

            if (message is not null)
            {
                return message;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(100), timeout.Token);
        }
    }

    public ValueTask DisposeAsync() => new(_bus.StopAsync());
}
