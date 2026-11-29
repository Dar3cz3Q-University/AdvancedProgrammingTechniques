using System.Net;
using ProductService.Api.IntegrationTests.Common;

namespace ProductService.Api.IntegrationTests.Reservations;

public sealed class ReservationConcurrencyTests(ApiFactory factory) : ApiTestBase(factory)
{
    private const int _parallelRequests = 5;

    [Fact]
    public async Task LastPieceReservedByManyAtOnce_GoesToExactlyOne()
    {
        var productId = await CreateProductAsync(quantity: 1);

        var responses = await Task.WhenAll(Enumerable.Range(0, _parallelRequests)
            .Select(_ => ReserveAsync(Guid.NewGuid(), productId, 1)));

        responses.Select(response => response.StatusCode).Should().ContainSingle(status => status == HttpStatusCode.OK);
        responses.Where(response => response.StatusCode != HttpStatusCode.OK)
            .Should().AllSatisfy(response => ProblemResponse.From(response).ErrorCode.Should().Be("Product.OutOfStock"));
        (await GetQuantityAsync(productId)).Should().Be(0);
    }

    [Fact]
    public async Task ManyReservationsOfSameProductAtOnce_AreAllCounted()
    {
        var productId = await CreateProductAsync(quantity: 100);

        var responses = await Task.WhenAll(Enumerable.Range(0, _parallelRequests)
            .Select(_ => ReserveAsync(Guid.NewGuid(), productId, 2)));

        responses.Should().AllSatisfy(response => response.StatusCode.Should().Be(HttpStatusCode.OK));
        (await GetQuantityAsync(productId)).Should().Be(100 - (2 * _parallelRequests));
    }

    [Fact]
    public async Task SameNewReservationChangedAtOnce_KeepsEveryProduct()
    {
        var reservationId = Guid.NewGuid();
        var productIds = new List<Guid>();
        for (var i = 0; i < _parallelRequests; i++)
        {
            productIds.Add(await CreateProductAsync(quantity: 10));
        }

        var responses = await Task.WhenAll(productIds.Select(productId => ReserveAsync(reservationId, productId, 1)));

        responses.Should().AllSatisfy(response => response.StatusCode.Should().Be(HttpStatusCode.OK));
        (await Reservations.GetAsync(reservationId)).Content!.Lines.Select(line => line.ProductId)
            .Should().BeEquivalentTo(productIds);
    }
}
