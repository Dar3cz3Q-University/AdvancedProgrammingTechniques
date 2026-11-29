using ProductService.Contracts.Reservations.Request;
using ProductService.Contracts.Reservations.Response;
using Refit;

namespace ProductService.Api.IntegrationTests.Clients;

public interface IReservationsApi
{
    [Get("/api/v1/reservations/{id}")]
    Task<IApiResponse<ReservationResponse>> GetAsync(Guid id);

    [Put("/api/v1/reservations/{id}/products/{productId}")]
    Task<IApiResponse<ReservationResponse>> SetQuantityAsync(Guid id, Guid productId, [Body] SetReservedQuantityRequest request);

    [Delete("/api/v1/reservations/{id}")]
    Task<IApiResponse> ReleaseAsync(Guid id);

    [Post("/api/v1/reservations/{id}/confirm")]
    Task<IApiResponse<ReservationResponse>> ConfirmAsync(Guid id);
}
