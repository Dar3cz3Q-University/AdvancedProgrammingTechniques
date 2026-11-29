using ErrorOr;
using MediatR;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.Carts.Command.CreateCart;

public sealed record CreateCartCommand(Guid UserId) : IRequest<ErrorOr<Cart>>;
