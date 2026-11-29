using ErrorOr;
using MediatR;
using ShoppingCart.Application.Common.Concurrency;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.Carts.Command.AddCartItem;

public sealed record AddCartItemCommand(Guid UserId, Guid CartId, Guid ProductId) : IRequest<ErrorOr<Cart>>, IRetriedOnConcurrencyConflict;
