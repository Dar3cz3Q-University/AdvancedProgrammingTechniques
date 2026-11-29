using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Products;

namespace ProductService.Application.Products.Query.ListProducts;

public sealed class ListProductsQueryHandler(IProductRepository products)
    : IRequestHandler<ListProductsQuery, IReadOnlyList<Product>>
{
    public Task<IReadOnlyList<Product>> Handle(ListProductsQuery request, CancellationToken cancellationToken) =>
        products.ListAsync(cancellationToken);
}
