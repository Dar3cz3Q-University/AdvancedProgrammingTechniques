using ProductService.Contracts.Products.Response;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace ShoppingCart.Api.IntegrationTests.Common;

// Stands in for ProductService's HTTP API; a product without a stub gets WireMock's default 404.
public sealed class ProductServiceStub : IDisposable
{
    private readonly WireMockServer _server = WireMockServer.Start();

    public int Port => _server.Port;

    public ProductResponse AddProduct(decimal price = 49.99m, int quantity = 100)
    {
        var product = new ProductResponse(Guid.NewGuid(), TestData.UniqueName(), "Books", price, quantity);

        _server
            .Given(ProductRequest(product.Id))
            .RespondWith(Response.Create().WithStatusCode(200).WithBodyAsJson(product));

        return product;
    }

    public Guid AddFailingProduct()
    {
        var id = Guid.NewGuid();

        _server
            .Given(ProductRequest(id))
            .RespondWith(Response.Create().WithStatusCode(500));

        return id;
    }

    public void Dispose() => _server.Stop();

    private static IRequestBuilder ProductRequest(Guid id) =>
        Request.Create().WithPath($"/api/v1/products/{id}").UsingGet();
}
