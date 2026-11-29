using MediatR;
using ProductService.Domain.Products;

namespace ProductService.Application.Products.Query.ListProducts;

public sealed record ListProductsQuery : IRequest<IReadOnlyList<Product>>;
