namespace ProductService.Contracts.Products.Response;

public sealed record ProductHistoryEntryResponse(
    Guid Id,
    string ChangeType,
    string PropertyName,
    string? OldValue,
    string? NewValue,
    DateTimeOffset ChangedAt);
