namespace ProductService.Contracts.Products.Response;

public sealed record ProductResponse(
    Guid Id,
    string Name,
    string Category,
    decimal Price,
    int Quantity);
