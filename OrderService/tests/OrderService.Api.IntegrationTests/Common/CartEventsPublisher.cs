using MassTransit;
using ShoppingCart.Contracts.Carts.Events;

namespace OrderService.Api.IntegrationTests.Common;

// Plays the shopping cart: publishes to the test RabbitMQ exactly what the cart publishes on checkout.
public sealed class CartEventsPublisher : IAsyncDisposable
{
    private readonly IBusControl _bus;

    public CartEventsPublisher(Uri rabbitMq)
    {
        var credentials = rabbitMq.UserInfo.Split(':');

        _bus = Bus.Factory.CreateUsingRabbitMq(rabbit => rabbit.Host(rabbitMq, host =>
        {
            host.Username(Uri.UnescapeDataString(credentials[0]));
            host.Password(Uri.UnescapeDataString(credentials[1]));
        }));
    }

    public Task StartAsync() => _bus.StartAsync();

    public Task PublishAsync(CartCheckedOut message) => _bus.Publish(message);

    public ValueTask DisposeAsync() => new(_bus.StopAsync());
}
