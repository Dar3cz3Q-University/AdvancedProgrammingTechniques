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

        var inCart = cart.Items.FirstOrDefault(item => item.ProductId == product.Id)?.Quantity ?? 0;

        if (inCart >= product.Quantity)
        {
            return Errors.Cart.ProductOutOfStock;
        }

        var added = cart.AddItem(product.Id, product.Name, product.Price, timeProvider.GetUtcNow());

        if (added.IsError)
        {
            return added.Errors;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return cart;
    }
}
