using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.Common.Interfaces.Messaging;

public interface ICartEvents
{
    Task PublishCheckedOutAsync(Cart cart, CancellationToken cancellationToken);
}
