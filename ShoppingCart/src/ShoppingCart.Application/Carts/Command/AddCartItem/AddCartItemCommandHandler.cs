using ErrorOr;
using MediatR;
using Shared.Application.Persistence;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Application.Common.Interfaces.Products;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Carts.ValueObjects;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.Carts.Command.AddCartItem;

public sealed class AddCartItemCommandHandler(
    ICartRepository carts,
    IProductCatalog catalog,
    IProductReservations reservations,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<AddCartItemCommand, ErrorOr<Cart>>
{
    public async Task<ErrorOr<Cart>> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
    {
        var cart = await carts.GetOfUserAsync(CartId.Create(request.CartId), request.UserId, cancellationToken);

        if (cart is null)
        {
            return Errors.Cart.NotFound;
        }

        var product = await catalog.GetAsync(request.ProductId, cancellationToken);

        if (product is null)
        {
            return Errors.Cart.ProductNotFound;
        }

        var added = cart.AddItem(product.Id, product.Name, product.Price, request.Quantity, timeProvider.GetUtcNow());

        if (added.IsError)
        {
            return added.Errors;
        }

        // Reserved only after the cart accepted the change, and saved only after the piece was reserved.
        var reserved = await reservations.SetQuantityAsync(cart.Id, product.Id, cart.QuantityOf(product.Id), cancellationToken);

        if (reserved.IsError)
        {
            return reserved.Errors;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return cart;
    }
}
