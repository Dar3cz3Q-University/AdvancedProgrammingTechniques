using System.Net;
using ProductService.Api.IntegrationTests.Common;

namespace ProductService.Api.IntegrationTests.Reservations;

public sealed class ReservationTests(ApiFactory factory) : ApiTestBase(factory)
{
    private readonly Guid _reservationId = Guid.NewGuid();

    [Fact]
    public async Task SetQuantity_TakesPiecesFromStock()
    {
        var productId = await CreateProductAsync(quantity: 10);

        var response = await ReserveAsync(_reservationId, productId, 3);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Should().BeEquivalentTo(new
        {
            Id = _reservationId,
            Status = "Active",
            Lines = new[] { new { ProductId = productId, Quantity = 3 } },
        });
        (await GetQuantityAsync(productId)).Should().Be(7);
        (await Reservations.GetAsync(_reservationId)).Content.Should().BeEquivalentTo(response.Content);
    }

    [Fact]
    public async Task SetQuantity_RepeatedRequest_TakesPiecesOnlyOnce()
    {
        var productId = await CreateProductAsync(quantity: 10);

        await ReserveAsync(_reservationId, productId, 3);
        var repeated = await ReserveAsync(_reservationId, productId, 3);

        repeated.StatusCode.Should().Be(HttpStatusCode.OK);
        (await GetQuantityAsync(productId)).Should().Be(7);
    }

    [Fact]
    public async Task SetQuantity_LowerAndZero_ReturnPiecesToStock()
    {
        var productId = await CreateProductAsync(quantity: 10);
        await ReserveAsync(_reservationId, productId, 3);

        await ReserveAsync(_reservationId, productId, 1);
        var afterLower = await GetQuantityAsync(productId);
        var zero = await ReserveAsync(_reservationId, productId, 0);

        afterLower.Should().Be(9);
        zero.Content!.Lines.Should().BeEmpty();
        (await GetQuantityAsync(productId)).Should().Be(10);
    }

    [Fact]
    public async Task SetQuantity_MoreThanInStock_ReturnsConflictAndChangesNothing()
    {
        var productId = await CreateProductAsync(quantity: 2);

        var response = await ReserveAsync(_reservationId, productId, 3);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        ProblemResponse.From(response).ErrorCode.Should().Be("Product.OutOfStock");
        (await GetQuantityAsync(productId)).Should().Be(2);
    }

    [Fact]
    public async Task SetQuantity_UnknownProduct_ReturnsNotFound()
    {
        var response = await ReserveAsync(_reservationId, Guid.NewGuid(), 1);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ProblemResponse.From(response).ErrorCode.Should().Be("Product.NotFound");
    }

    [Fact]
    public async Task SetQuantity_Negative_ReturnsBadRequest()
    {
        var productId = await CreateProductAsync(quantity: 10);

        var response = await ReserveAsync(_reservationId, productId, -1);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ProblemResponse.From(response).Errors.Keys.Should().Equal("Quantity");
    }

    [Fact]
    public async Task Release_ReturnsAllPiecesAndCanBeRepeated()
    {
        var book = await CreateProductAsync(quantity: 10);
        var phone = await CreateProductAsync(quantity: 5);
        await ReserveAsync(_reservationId, book, 3);
        await ReserveAsync(_reservationId, phone, 2);

        var first = await Reservations.ReleaseAsync(_reservationId);
        var second = await Reservations.ReleaseAsync(_reservationId);

        first.StatusCode.Should().Be(HttpStatusCode.NoContent);
        second.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await GetQuantityAsync(book)).Should().Be(10);
        (await GetQuantityAsync(phone)).Should().Be(5);
        (await Reservations.GetAsync(_reservationId)).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Confirm_KeepsPiecesOutOfStockAndCanBeRepeated()
    {
        var productId = await CreateProductAsync(quantity: 10);
        await ReserveAsync(_reservationId, productId, 3);

        var first = await Reservations.ConfirmAsync(_reservationId);
        var second = await Reservations.ConfirmAsync(_reservationId);

        first.StatusCode.Should().Be(HttpStatusCode.OK);
        second.Content!.Status.Should().Be("Confirmed");
        (await GetQuantityAsync(productId)).Should().Be(7);
    }

    [Fact]
    public async Task ConfirmedReservation_CannotBeChangedOrReleased()
    {
        var productId = await CreateProductAsync(quantity: 10);
        await ReserveAsync(_reservationId, productId, 3);
        await Reservations.ConfirmAsync(_reservationId);

        var set = await ReserveAsync(_reservationId, productId, 1);
        var release = await Reservations.ReleaseAsync(_reservationId);

        set.StatusCode.Should().Be(HttpStatusCode.Conflict);
        ProblemResponse.From(set).ErrorCode.Should().Be("Reservation.Confirmed");
        release.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await GetQuantityAsync(productId)).Should().Be(7);
    }

    [Fact]
    public async Task Confirm_UnknownReservation_ReturnsNotFound()
    {
        var response = await Reservations.ConfirmAsync(Guid.NewGuid());

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ProblemResponse.From(response).ErrorCode.Should().Be("Reservation.NotFound");
    }
}
