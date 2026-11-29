using ErrorOr;
using MediatR;
using ShoppingCart.Application.Common.Concurrency;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Application.Carts.Command.CheckOutCart;

public sealed record CheckOutCartCommand(Guid UserId, Guid CartId) : IRequest<ErrorOr<Cart>>, IRetriedOnConcurrencyConflict;
