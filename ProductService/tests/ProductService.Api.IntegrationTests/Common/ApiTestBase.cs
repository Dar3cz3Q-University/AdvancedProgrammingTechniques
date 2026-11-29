using ProductService.Api.IntegrationTests.Clients;
using ProductService.Contracts.Reservations.Request;
using ProductService.Contracts.Reservations.Response;
using Refit;

namespace ProductService.Api.IntegrationTests.Common;

public abstract class ApiTestBase(ApiFactory factory)
{
    protected IProductsApi Products { get; } = RestService.For<IProductsApi>(factory.CreateClient());

    protected IForbiddenPhrasesApi ForbiddenPhrases { get; } = RestService.For<IForbiddenPhrasesApi>(factory.CreateClient());

    protected IReservationsApi Reservations { get; } = RestService.For<IReservationsApi>(factory.CreateClient());

    protected async Task<Guid> CreateProductAsync(int quantity) =>
        (await Products.CreateAsync(TestData.Product(quantity: quantity))).Content!.Id;

    protected async Task<int> GetQuantityAsync(Guid productId) => (await Products.GetAsync(productId)).Content!.Quantity;

    protected Task<IApiResponse<ReservationResponse>> ReserveAsync(Guid reservationId, Guid productId, int quantity) =>
        Reservations.SetQuantityAsync(reservationId, productId, new SetReservedQuantityRequest(quantity));
}
