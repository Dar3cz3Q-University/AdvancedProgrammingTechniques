using ProductService.Contracts.Products.Request;
using ProductService.Contracts.Products.Response;
using Refit;

namespace ProductService.Api.IntegrationTests.Clients;

public interface IProductsApi
{
    [Get("/api/v1/products")]
    Task<IApiResponse<List<ProductListItemResponse>>> ListAsync();

    [Get("/api/v1/products/{id}")]
    Task<IApiResponse<ProductResponse>> GetAsync(Guid id);

    [Get("/api/v1/products/{id}/history")]
    Task<IApiResponse<List<ProductHistoryEntryResponse>>> GetHistoryAsync(Guid id);

    [Post("/api/v1/products")]
    Task<IApiResponse<ProductResponse>> CreateAsync([Body] ProductRequest request);

    [Put("/api/v1/products/{id}")]
    Task<IApiResponse<ProductResponse>> UpdateAsync(Guid id, [Body] ProductRequest request);

    [Delete("/api/v1/products/{id}")]
    Task<IApiResponse> DeleteAsync(Guid id);
}
