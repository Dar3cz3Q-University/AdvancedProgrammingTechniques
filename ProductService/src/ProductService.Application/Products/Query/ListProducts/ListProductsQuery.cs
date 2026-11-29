using ProductService.Domain.Products;
using MediatR;

namespace ProductService.Application.Products.Query.ListProducts;

public sealed record ListProductsQuery : IRequest<IReadOnlyList<Product>>;
