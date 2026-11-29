using ErrorOr;
using MediatR;
using Shared.Application.Exceptions;
using Shared.Application.Persistence;
using ShoppingCart.Application.Common.Interfaces.Persistence;
using ShoppingCart.Domain.Carts;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Application.Carts.Command.CreateCart;

public sealed class CreateCartCommandHandler(ICartRepository carts, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : IRequestHandler<CreateCartCommand, ErrorOr<Cart>>
{
    public async Task<ErrorOr<Cart>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var cart = Cart.Create(request.UserId, timeProvider.GetUtcNow());
        carts.Add(cart);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintViolationException)
        {
            return Errors.Cart.AlreadyOpen;
        }

        return cart;
    }
}
