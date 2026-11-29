using ErrorOr;
using MediatR;

namespace ProductService.Application.Products.Command.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id) : IRequest<ErrorOr<Deleted>>;
