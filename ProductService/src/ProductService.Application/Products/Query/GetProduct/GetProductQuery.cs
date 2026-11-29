using ProductService.Domain.Products;
using ErrorOr;
using MediatR;

namespace ProductService.Application.Products.Query.GetProduct;

public sealed record GetProductQuery(Guid Id) : IRequest<ErrorOr<Product>>;
