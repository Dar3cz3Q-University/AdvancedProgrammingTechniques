using OrderService.Application.Common.Interfaces.Persistence;
using OrderService.Domain.Orders;
using OrderService.Domain.Orders.ValueObjects;

namespace OrderService.Application.UnitTests.Common;

public sealed class FakeOrderRepository : IOrderRepository
{
    private readonly List<Order> _stored = [];

    public List<Order> Added { get; } = [];

    public Task<Order?> GetOfUserAsync(OrderId id, Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult(_stored.Find(order => order.Id == id && order.UserId == userId));

    public Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken) =>
        Task.FromResult(_stored.Find(order => order.Id == id));

    public Task<Order?> GetByCartIdAsync(Guid cartId, CancellationToken cancellationToken) =>
        Task.FromResult(_stored.Find(order => order.CartId == cartId));

    public Task<List<Order>> ListOfUserAsync(Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult(_stored.FindAll(order => order.UserId == userId));

    public void Add(Order order)
    {
        _stored.Add(order);
        Added.Add(order);
    }
}
