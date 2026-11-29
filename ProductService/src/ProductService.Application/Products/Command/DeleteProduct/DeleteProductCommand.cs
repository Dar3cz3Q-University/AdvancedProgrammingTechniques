using ErrorOr;
using MediatR;
using Shared.Application.Behaviors;

namespace ProductService.Application.Products.Command.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id) : IRequest<ErrorOr<Deleted>>, IRetriedOnConcurrencyConflict;
