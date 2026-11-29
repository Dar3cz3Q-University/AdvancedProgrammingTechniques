namespace ShoppingCart.Application.Common.Interfaces.Products;

public interface IProductCatalog
{
    Task<CatalogProduct?> GetAsync(Guid productId, CancellationToken cancellationToken);
}
