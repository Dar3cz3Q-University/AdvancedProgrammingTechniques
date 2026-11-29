using Refit;
using ShoppingCart.Api.IntegrationTests.Clients;
using ShoppingCart.Contracts.Carts.Response;

namespace ShoppingCart.Api.IntegrationTests.Common;

public abstract class ApiTestBase(ApiFactory factory)
{
    protected ApiFactory Factory { get; } = factory;

    protected ICartsApi Carts { get; } = RestService.For<ICartsApi>(factory.CreateClient());

    protected ProductServiceStub ProductService { get; } = factory.ProductService;

    // Each test acts as its own user, so tests running in parallel never share a cart.
    protected Guid UserId { get; } = Guid.NewGuid();

    protected async Task<CartResponse> CreateCartAsync() => (await Carts.CreateAsync(UserId)).Content!;
}
