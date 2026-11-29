using MediatR;

namespace ShoppingCart.Application.Carts.Command.ExpireInactiveCarts;

public sealed record ExpireInactiveCartsCommand : IRequest<int>;
