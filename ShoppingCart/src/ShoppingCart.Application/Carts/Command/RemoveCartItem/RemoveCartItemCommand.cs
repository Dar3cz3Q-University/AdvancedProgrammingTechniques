using ErrorOr;
using MediatR;
using Shared.Application.Behaviors;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.Carts.Command.RemoveCartItem;

public sealed record RemoveCartItemCommand(Guid UserId, Guid CartId, Guid ProductId) : IRequest<ErrorOr<Cart>>, IRetriedOnConcurrencyConflict;
