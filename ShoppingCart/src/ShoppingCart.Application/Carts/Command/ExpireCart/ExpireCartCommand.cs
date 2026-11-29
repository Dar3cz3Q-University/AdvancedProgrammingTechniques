using ErrorOr;
using MediatR;
using Shared.Application.Behaviors;

namespace ShoppingCart.Application.Carts.Command.ExpireCart;

public sealed record ExpireCartCommand(Guid CartId) : IRequest<ErrorOr<Success>>, IRetriedOnConcurrencyConflict;
