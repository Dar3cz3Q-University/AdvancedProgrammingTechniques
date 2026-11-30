using ShoppingCart.Application.Common.Interfaces.Products;

namespace ShoppingCart.Application.UnitTests.Common.Fakes;

public sealed class FakeProductCatalog : IProductCatalog
{
    private readonly List<CatalogProduct> _products = [];

    public CatalogProduct AddProduct(decimal price = 49.99m)
    {
        var product = new CatalogProduct(Guid.NewGuid(), "Keyboard", price);
        _products.Add(product);

        return product;
    }

    public Task<CatalogProduct?> GetAsync(Guid productId, CancellationToken cancellationToken) =>
        Task.FromResult(_products.Find(product => product.Id == productId));
}
