using ErrorOr;
using MediatR;
using Shared.Application.Behaviors;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.Carts.Command.AddCartItem;

public sealed record AddCartItemCommand(Guid UserId, Guid CartId, Guid ProductId, int Quantity) : IRequest<ErrorOr<Cart>>, IRetriedOnConcurrencyConflict;
