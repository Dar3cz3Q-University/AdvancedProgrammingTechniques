namespace ProductService.Contracts.Products.Response;

public sealed record ProductListItemResponse(
    Guid Id,
    string Name,
    decimal Price);
