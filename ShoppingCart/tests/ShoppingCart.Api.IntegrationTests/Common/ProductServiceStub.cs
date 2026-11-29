using System.Text.Json;
using ProductService.Contracts.Products.Response;
using WireMock;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace ShoppingCart.Api.IntegrationTests.Common;

// Stands in for ProductService's HTTP API: a product without a stub gets WireMock's default 404,
// and reservations succeed unless a test sets up a product whose reservations fail.
public sealed class ProductServiceStub : IDisposable
{
    private const int _defaultPriority = 100;
    private const int _productPriority = 1;

    private readonly WireMockServer _server = WireMockServer.Start();

    public ProductServiceStub()
    {
        _server
            .Given(Request.Create().WithPath(new WildcardMatcher("/api/v1/reservations/*/products/*")).UsingPut())
            .AtPriority(_defaultPriority)
            .RespondWith(Response.Create().WithStatusCode(200));
        _server
            .Given(Request.Create().WithPath(new WildcardMatcher("/api/v1/reservations/*/confirm")).UsingPost())
            .AtPriority(_defaultPriority)
            .RespondWith(Response.Create().WithStatusCode(200));
        _server
            .Given(Request.Create().WithPath(new WildcardMatcher("/api/v1/reservations/*")).UsingDelete())
            .AtPriority(_defaultPriority)
            .RespondWith(Response.Create().WithStatusCode(204));
    }

    public int Port => _server.Port;

    public ProductResponse AddProduct(decimal price = 49.99m)
    {
        var product = new ProductResponse(Guid.NewGuid(), TestData.UniqueName(), "Books", price, 100);

        _server
            .Given(Request.Create().WithPath($"/api/v1/products/{product.Id}").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(200).WithBodyAsJson(product));

        return product;
    }

    public ProductResponse AddOutOfStockProduct()
    {
        var product = AddProduct();
        RespondToReservationsOf(product.Id, Response.Create().WithStatusCode(409).WithBodyAsJson(new { errorCode = "Product.OutOfStock" }));

        return product;
    }

    public ProductResponse AddProductWithFailingReservations()
    {
        var product = AddProduct();
        RespondToReservationsOf(product.Id, Response.Create().WithStatusCode(500));

        return product;
    }

    public Guid AddFailingProduct()
    {
        var id = Guid.NewGuid();

        _server
            .Given(Request.Create().WithPath($"/api/v1/products/{id}").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(500));

        return id;
    }

    public void FailReleaseOf(Guid cartId) =>
        _server
            .Given(Request.Create().WithPath($"/api/v1/reservations/{cartId}").UsingDelete())
            .AtPriority(_productPriority)
            .RespondWith(Response.Create().WithStatusCode(500));

    public void DeleteProduct(Guid productId) =>
        RespondToReservationsOf(productId, Response.Create().WithStatusCode(404));

    public IReadOnlyList<int> ReservedQuantities(Guid cartId, Guid productId) =>
        Requests("PUT", $"/api/v1/reservations/{cartId}/products/{productId}")
            .Select(request => JsonDocument.Parse(request.Body!).RootElement.GetProperty("quantity").GetInt32())
            .ToList();

    public bool WasReleased(Guid cartId) => Requests("DELETE", $"/api/v1/reservations/{cartId}").Any();

    public bool WasConfirmed(Guid cartId) => Requests("POST", $"/api/v1/reservations/{cartId}/confirm").Any();

    public void Dispose() => _server.Stop();

    private IEnumerable<IRequestMessage> Requests(string method, string path) =>
        _server.LogEntries
            .Select(entry => entry.RequestMessage)
            .OfType<IRequestMessage>()
            .Where(request => request.Method == method && request.Path == path)
            .OrderBy(request => request.DateTime);

    private void RespondToReservationsOf(Guid productId, IResponseBuilder response) =>
        _server
            .Given(Request.Create().WithPath(new WildcardMatcher($"/api/v1/reservations/*/products/{productId}")).UsingPut())
            .AtPriority(_productPriority)
            .RespondWith(response);
}
