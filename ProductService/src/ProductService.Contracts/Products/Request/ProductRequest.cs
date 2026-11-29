using System.ComponentModel.DataAnnotations;

namespace ProductService.Contracts.Products.Request;

public sealed record ProductRequest(
    [Required] string Name,
    [Required] string Category,
    [Required] decimal? Price,
    [Required] int? Quantity);
