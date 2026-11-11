using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.Products.Command.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
