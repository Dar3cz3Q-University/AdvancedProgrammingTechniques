using ProductService.Domain.Products;
using ProductService.Domain.Products.ValueObjects;

namespace ProductService.Application.Common.Interfaces.Persistence;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken);

    Task<Product?> GetByIdAsync(ProductId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> ListByIdsAsync(IReadOnlyCollection<ProductId> ids, CancellationToken cancellationToken);

    Task<bool> IsNameTakenAsync(string name, ProductId excludedProductId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductHistoryEntry>> ListHistoryAsync(ProductId productId, CancellationToken cancellationToken);

    void Add(Product product);

    void Remove(Product product);
}
