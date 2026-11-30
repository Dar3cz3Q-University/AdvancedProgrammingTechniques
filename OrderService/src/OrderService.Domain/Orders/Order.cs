using OrderService.Domain.Orders.ValueObjects;
using Shared.Domain.Models;

namespace OrderService.Domain.Orders;

// Keeps its own copy of the checked-out items, so the order doesn't depend on the cart or the product service.
public sealed class Order : Entity<OrderId>
{
    private readonly List<OrderItem> _items = [];

    private Order(OrderId id, Guid cartId, Guid userId, DateTimeOffset placedAt)
        : base(id)
    {
        CartId = cartId;
        UserId = userId;
        PlacedAt = placedAt;
    }

    public Guid CartId { get; private set; }

    public Guid UserId { get; private set; }

    public DateTimeOffset PlacedAt { get; private set; }

    public DateTimeOffset? CustomerNotifiedAt { get; private set; }

    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    public decimal Total => _items.Sum(item => item.Subtotal);

    public static Order Place(Guid cartId, Guid userId, IEnumerable<OrderItem> items, DateTimeOffset placedAt)
    {
        var order = new Order(OrderId.CreateUnique(), cartId, userId, placedAt.ToUniversalTime());
        order._items.AddRange(items);

        return order;
    }

    public void MarkCustomerNotified(DateTimeOffset now) => CustomerNotifiedAt = now.ToUniversalTime();
}
