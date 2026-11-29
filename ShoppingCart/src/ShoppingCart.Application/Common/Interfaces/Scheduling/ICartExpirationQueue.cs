using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Application.Common.Interfaces.Scheduling;

public interface ICartExpirationQueue
{
    void Enqueue(CartId id);
}
