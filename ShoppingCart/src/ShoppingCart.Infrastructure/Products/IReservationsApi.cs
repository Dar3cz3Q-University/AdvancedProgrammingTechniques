using ProductService.Contracts.Reservations.Request;
using Refit;

namespace ShoppingCart.Infrastructure.Products;

internal interface IReservationsApi
{
    [Put("/api/v1/reservations/{id}/products/{productId}")]
    Task<IApiResponse> SetQuantityAsync(
        Guid id,
        Guid productId,
        [Body] SetReservedQuantityRequest request,
        CancellationToken cancellationToken);

    [Delete("/api/v1/reservations/{id}")]
    Task<IApiResponse> ReleaseAsync(Guid id, CancellationToken cancellationToken);

    [Post("/api/v1/reservations/{id}/confirm")]
    Task<IApiResponse> ConfirmAsync(Guid id, CancellationToken cancellationToken);
}
