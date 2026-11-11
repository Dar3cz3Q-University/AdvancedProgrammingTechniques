using AdvancedApp.Application.Common.Interfaces.Persistence;
using AdvancedApp.Domain.Common.Errors;
using AdvancedApp.Domain.Products;
using AdvancedApp.Domain.Products.ValueObjects;
using ErrorOr;
using MediatR;

namespace AdvancedApp.Application.Products.Query.GetProduct;

public sealed class GetProductQueryHandler(IProductRepository products)
    : IRequestHandler<GetProductQuery, ErrorOr<Product>>
{
    public async Task<ErrorOr<Product>> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(ProductId.Create(request.Id), cancellationToken);

        return product is null ? Errors.Product.NotFound : product;
    }
}
