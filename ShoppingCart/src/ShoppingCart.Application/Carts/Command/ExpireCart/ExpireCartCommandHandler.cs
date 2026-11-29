using ErrorOr;
using MediatR;
using Shared.Application.Persistence;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Application.Common.Interfaces.Products;
using ShoppingCart.Domain.Carts.ValueObjects;

namespace ShoppingCart.Application.Carts.Command.ExpireCart;

public sealed class ExpireCartCommandHandler(
    ICartRepository carts,
    IProductReservations reservations,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<ExpireCartCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(ExpireCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await carts.GetByIdAsync(CartId.Create(request.CartId), cancellationToken);

        if (cart is null)
        {
            return Result.Success;
        }

        var expired = cart.Expire(timeProvider.GetUtcNow());

        if (expired.IsError)
        {
            return expired.Errors;
        }

        // Saved as expired first, so the user can't change the cart while its reservation is released.
        // If the user changed it in the meantime, saving fails and the retry finds the cart still active.
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await reservations.ReleaseAsync(cart.Id, cancellationToken);
        carts.Remove(cart);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}
