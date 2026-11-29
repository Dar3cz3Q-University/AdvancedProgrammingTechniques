using ErrorOr;
using MediatR;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.Carts.Query.GetCart;

public sealed record GetCartQuery(Guid UserId, Guid CartId) : IRequest<ErrorOr<Cart>>;
