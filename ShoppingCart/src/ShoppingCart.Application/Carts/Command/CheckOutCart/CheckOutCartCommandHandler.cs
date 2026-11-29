using ErrorOr;
using MediatR;
using Shared.Application.Persistence;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.Carts.Command.CheckOutCart;

public sealed class CheckOutCartCommandHandler(ICartRepository carts, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : IRequestHandler<CheckOutCartCommand, ErrorOr<Cart>>
{
    public async Task<ErrorOr<Cart>> Handle(CheckOutCartCommand request, CancellationToken cancellationToken)
    {
        var cart = await carts.GetOfUserAsync(CartId.Create(request.CartId), request.UserId, cancellationToken);

        if (cart is null)
        {
            return Errors.Cart.NotFound;
        }

        var checkedOut = cart.CheckOut(timeProvider.GetUtcNow());

        if (checkedOut.IsError)
        {
            return checkedOut.Errors;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return cart;
    }
}
