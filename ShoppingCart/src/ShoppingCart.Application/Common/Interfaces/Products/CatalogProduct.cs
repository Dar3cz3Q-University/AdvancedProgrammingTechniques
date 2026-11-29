namespace ShoppingCart.Application.Common.Interfaces.Products;

// The cart's own view of a product, independent of the product service's contract.
public sealed record CatalogProduct(Guid Id, string Name, decimal Price, int Quantity);
