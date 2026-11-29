using ErrorOr;
using MediatR;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Common.Errors;
using ProductService.Domain.Products;
using ProductService.Domain.Products.ValueObjects;

namespace ProductService.Application.Products.Query.GetProduct;

public sealed class GetProductQueryHandler(IProductRepository products)
    : IRequestHandler<GetProductQuery, ErrorOr<Product>>
{
    public async Task<ErrorOr<Product>> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(ProductId.Create(request.Id), cancellationToken);

        return product is null ? Errors.Product.NotFound : product;
    }
}
