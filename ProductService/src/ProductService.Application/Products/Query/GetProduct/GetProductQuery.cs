using ErrorOr;
using MediatR;
using ProductService.Domain.Products;

namespace ProductService.Application.Products.Query.GetProduct;

public sealed record GetProductQuery(Guid Id) : IRequest<ErrorOr<Product>>;
