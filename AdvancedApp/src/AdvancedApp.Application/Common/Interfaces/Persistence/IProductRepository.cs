using AdvancedApp.Domain.Products;
using AdvancedApp.Domain.Products.ValueObjects;

namespace AdvancedApp.Application.Common.Interfaces.Persistence;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken);

    Task<Product?> GetByIdAsync(ProductId id, CancellationToken cancellationToken);

    Task<bool> IsNameTakenAsync(string name, ProductId excludedProductId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductHistoryEntry>> ListHistoryAsync(ProductId productId, CancellationToken cancellationToken);

    void Add(Product product);

    void Remove(Product product);
}
