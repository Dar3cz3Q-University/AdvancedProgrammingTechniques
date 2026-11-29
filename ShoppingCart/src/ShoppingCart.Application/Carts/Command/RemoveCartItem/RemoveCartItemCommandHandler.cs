using ErrorOr;
using MediatR;
using Shared.Application.Persistence;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.Carts.Command.RemoveCartItem;

public sealed class RemoveCartItemCommandHandler(ICartRepository carts, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : IRequestHandler<RemoveCartItemCommand, ErrorOr<Cart>>
{
    public async Task<ErrorOr<Cart>> Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await carts.GetOfUserAsync(CartId.Create(request.CartId), request.UserId, cancellationToken);

        if (cart is null)
        {
            return Errors.Cart.NotFound;
        }

        var removed = cart.RemoveItem(request.ProductId, timeProvider.GetUtcNow());

        if (removed.IsError)
        {
            return removed.Errors;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return cart;
    }
}
