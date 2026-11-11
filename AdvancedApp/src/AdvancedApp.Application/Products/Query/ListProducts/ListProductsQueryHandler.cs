using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.Products;
using MediatR;

namespace AdvancedApp.Application.Products.Query.ListProducts;

public sealed class ListProductsQueryHandler(IProductRepository products)
    : IRequestHandler<ListProductsQuery, IReadOnlyList<Product>>
{
    public Task<IReadOnlyList<Product>> Handle(ListProductsQuery request, CancellationToken cancellationToken) =>
        products.ListAsync(cancellationToken);
}
