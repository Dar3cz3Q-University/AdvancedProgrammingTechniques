using ErrorOr;
using MediatR;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.Carts.Query.GetCart;

public sealed class GetCartQueryHandler(ICartRepository carts) : IRequestHandler<GetCartQuery, ErrorOr<Cart>>
{
    public async Task<ErrorOr<Cart>> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await carts.GetOfUserAsync(CartId.Create(request.CartId), request.UserId, cancellationToken);

        return cart is null ? Errors.Cart.NotFound : cart;
    }
}
