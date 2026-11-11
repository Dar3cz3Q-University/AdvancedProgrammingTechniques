using AdvancedApp.Domain.Products;
using MediatR;

namespace AdvancedApp.Application.Products.Query.ListProducts;

public sealed record ListProductsQuery : IRequest<IReadOnlyList<Product>>;
