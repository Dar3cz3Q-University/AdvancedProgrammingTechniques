using OrderService.Contracts.Orders.Response;
using Refit;

namespace OrderService.Api.IntegrationTests.Clients;

public interface IOrdersApi
{
    [Get("/api/v1/orders")]
    Task<IApiResponse<List<OrderResponse>>> ListAsync([Header("X-User-Id")] Guid userId);

    [Get("/api/v1/orders/{id}")]
    Task<IApiResponse<OrderResponse>> GetAsync(Guid id, [Header("X-User-Id")] Guid userId);
}
