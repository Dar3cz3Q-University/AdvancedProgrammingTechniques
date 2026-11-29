using ErrorOr;
using MediatR;
using Shared.Application.Persistence;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Application.Common.Interfaces.Products;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.Carts.Command.RemoveCartItem;

public sealed class RemoveCartItemCommandHandler(
    ICartRepository carts,
    IProductReservations reservations,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<RemoveCartItemCommand, ErrorOr<Cart>>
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

        var released = await reservations.SetQuantityAsync(
            cart.Id,
            request.ProductId,
            cart.QuantityOf(request.ProductId),
            cancellationToken);

        // A product deleted from the catalog has nothing left to release, but must still leave the cart.
        if (released.IsError && released.FirstError.Code != Errors.Cart.ProductNotFound.Code)
        {
            return released.Errors;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return cart;
    }
}
