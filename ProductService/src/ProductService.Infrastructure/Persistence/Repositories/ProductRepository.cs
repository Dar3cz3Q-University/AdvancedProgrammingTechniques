using Microsoft.EntityFrameworkCore;
using ProductService.Application.Common.Interfaces.Persistence;
using ProductService.Domain.Products;
using ProductService.Domain.Products.ValueObjects;

namespace ProductService.Infrastructure.Persistence.Repositories;

internal sealed class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken) =>
        await context.Products.AsNoTracking().OrderBy(product => product.Name).ToListAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(ProductId id, CancellationToken cancellationToken) =>
        context.Products.FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Product>> ListByIdsAsync(
        IReadOnlyCollection<ProductId> ids,
        CancellationToken cancellationToken) =>
        await context.Products.Where(product => ids.Contains(product.Id)).ToListAsync(cancellationToken);

    public Task<bool> IsNameTakenAsync(string name, ProductId excludedProductId, CancellationToken cancellationToken) =>
        context.Products.AnyAsync(
            product => product.Name == name && product.Id != excludedProductId,
            cancellationToken);

    public async Task<IReadOnlyList<ProductHistoryEntry>> ListHistoryAsync(
        ProductId productId,
        CancellationToken cancellationToken) =>
        await context.ProductHistory
            .AsNoTracking()
            .Where(entry => entry.ProductId == productId)
            .OrderBy(entry => entry.ChangedAt)
            .ThenBy(entry => entry.PropertyName)
            .ToListAsync(cancellationToken);

    public void Add(Product product) => context.Products.Add(product);

    public void Remove(Product product) => context.Products.Remove(product);
}
