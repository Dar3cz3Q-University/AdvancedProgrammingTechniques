using OrderService.Domain.Orders;
using OrderService.Domain.Orders.ValueObjects;

namespace OrderService.Application.Common.Interfaces.Persistence;

public interface IOrderRepository
{
    // Returns null also when the order belongs to another user, so users can't see each other's orders.
    Task<Order?> GetOfUserAsync(OrderId id, Guid userId, CancellationToken cancellationToken);

    Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken);

    Task<Order?> GetByCartIdAsync(Guid cartId, CancellationToken cancellationToken);

    Task<List<Order>> ListOfUserAsync(Guid userId, CancellationToken cancellationToken);

    void Add(Order order);
}
