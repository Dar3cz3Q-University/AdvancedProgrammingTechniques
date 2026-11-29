using ProductService.Contracts.Products.Response;
using Refit;

namespace ShoppingCart.Infrastructure.Products;

internal interface IProductsApi
{
    [Get("/api/v1/products/{id}")]
    Task<IApiResponse<ProductResponse>> GetAsync(Guid id, CancellationToken cancellationToken);
}
