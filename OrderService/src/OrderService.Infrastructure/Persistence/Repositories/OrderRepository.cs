using Microsoft.EntityFrameworkCore;
using OrderService.Application.Common.Interfaces.Persistence;
using OrderService.Domain.Orders;
using OrderService.Domain.Orders.ValueObjects;

namespace OrderService.Infrastructure.Persistence.Repositories;

internal sealed class OrderRepository(AppDbContext context) : IOrderRepository
{
    public Task<Order?> GetOfUserAsync(OrderId id, Guid userId, CancellationToken cancellationToken) =>
        context.Orders.FirstOrDefaultAsync(order => order.Id == id && order.UserId == userId, cancellationToken);

    public Task<Order?> GetByIdAsync(OrderId id, CancellationToken cancellationToken) =>
        context.Orders.FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

    public Task<Order?> GetByCartIdAsync(Guid cartId, CancellationToken cancellationToken) =>
        context.Orders.FirstOrDefaultAsync(order => order.CartId == cartId, cancellationToken);

    public Task<List<Order>> ListOfUserAsync(Guid userId, CancellationToken cancellationToken) =>
        context.Orders
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.PlacedAt)
            .ToListAsync(cancellationToken);

    public void Add(Order order) => context.Orders.Add(order);
}
