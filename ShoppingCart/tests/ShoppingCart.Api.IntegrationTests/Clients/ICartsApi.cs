using Refit;
using ShoppingCart.Contracts.Carts.Request;
using ShoppingCart.Contracts.Carts.Response;

namespace ShoppingCart.Api.IntegrationTests.Clients;

public interface ICartsApi
{
    [Post("/api/v1/carts")]
    Task<IApiResponse<CartResponse>> CreateAsync([Header("X-User-Id")] Guid userId);

    [Get("/api/v1/carts/{id}")]
    Task<IApiResponse<CartResponse>> GetAsync(Guid id, [Header("X-User-Id")] Guid userId);

    [Post("/api/v1/carts/{id}/items")]
    Task<IApiResponse<CartResponse>> AddItemAsync(Guid id, [Body] AddCartItemRequest request, [Header("X-User-Id")] Guid userId);

    [Delete("/api/v1/carts/{id}/items/{productId}")]
    Task<IApiResponse<CartResponse>> RemoveItemAsync(Guid id, Guid productId, [Header("X-User-Id")] Guid userId);

    [Post("/api/v1/carts/{id}/checkout")]
    Task<IApiResponse<CartResponse>> CheckOutAsync(Guid id, [Header("X-User-Id")] Guid userId);
}
