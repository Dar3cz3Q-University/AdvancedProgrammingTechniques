using System.Net;
using ShoppingCart.Application.Common.Interfaces.Products;

namespace ShoppingCart.Infrastructure.Products;

internal sealed class ProductCatalog(IProductsApi productsApi) : IProductCatalog
{
    public async Task<CatalogProduct?> GetAsync(Guid productId, CancellationToken cancellationToken)
    {
        using var response = await productsApi.GetAsync(productId, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        // Any other failure of the product service is unexpected here and ends as a 500.
        if (!response.IsSuccessful)
        {
            throw response.Error!;
        }

        var product = response.Content!;

        return new CatalogProduct(product.Id, product.Name, product.Price, product.Quantity);
    }
}
