using ProductService.Domain.Products;
using ProductService.Domain.Reservations;
using ProductService.Domain.Reservations.ValueObjects;

namespace ProductService.Domain.UnitTests.Reservations;

public sealed class ReservationTests
{
    private static readonly DateTimeOffset _now = new(2030, 1, 15, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void SetQuantity_NewProduct_TakesPiecesFromStock()
    {
        var product = Product(quantity: 10);
        var reservation = NewReservation();

        var result = reservation.SetQuantity(product, 3, _now.AddMinutes(1));

        result.IsError.Should().BeFalse();
        product.Quantity.Should().Be(7);
        reservation.Lines.Should().ContainSingle().Which.Should().BeEquivalentTo(new { ProductId = product.Id, Quantity = 3 });
        reservation.UpdatedAt.Should().Be(_now.AddMinutes(1));
    }

    [Fact]
    public void SetQuantity_SameQuantityAgain_ChangesNothing()
    {
        var product = Product(quantity: 10);
        var reservation = NewReservation();
        reservation.SetQuantity(product, 3, _now);

        var result = reservation.SetQuantity(product, 3, _now.AddMinutes(1));

        result.IsError.Should().BeFalse();
        product.Quantity.Should().Be(7);
        reservation.UpdatedAt.Should().Be(_now);
    }

    [Fact]
    public void SetQuantity_Lower_ReturnsDifferenceToStock()
    {
        var product = Product(quantity: 10);
        var reservation = NewReservation();
        reservation.SetQuantity(product, 3, _now);

        reservation.SetQuantity(product, 1, _now);

        product.Quantity.Should().Be(9);
        reservation.Lines.Should().ContainSingle().Which.Quantity.Should().Be(1);
    }

    [Fact]
    public void SetQuantity_Zero_RemovesLineAndReturnsAllPieces()
    {
        var product = Product(quantity: 10);
        var reservation = NewReservation();
        reservation.SetQuantity(product, 3, _now);

        reservation.SetQuantity(product, 0, _now);

        product.Quantity.Should().Be(10);
        reservation.Lines.Should().BeEmpty();
    }

    [Fact]
    public void SetQuantity_MoreThanInStock_ReturnsOutOfStockAndChangesNothing()
    {
        var product = Product(quantity: 2);
        var reservation = NewReservation();
        reservation.SetQuantity(product, 1, _now);

        var result = reservation.SetQuantity(product, 4, _now);

        result.FirstError.Code.Should().Be("Product.OutOfStock");
        product.Quantity.Should().Be(1);
        reservation.Lines.Should().ContainSingle().Which.Quantity.Should().Be(1);
    }

    [Fact]
    public void SetQuantity_Negative_ReturnsValidationError()
    {
        var result = NewReservation().SetQuantity(Product(), -1, _now);

        result.FirstError.Code.Should().Be("Quantity");
    }

    [Fact]
    public void Release_ReturnsAllPiecesAndSkipsDeletedProducts()
    {
        var book = Product(quantity: 10);
        var phone = Product(quantity: 5);
        var reservation = NewReservation();
        reservation.SetQuantity(book, 3, _now);
        reservation.SetQuantity(phone, 2, _now);

        var result = reservation.Release([book]);

        result.IsError.Should().BeFalse();
        book.Quantity.Should().Be(10);
        reservation.Lines.Should().BeEmpty();
    }

    [Fact]
    public void Confirm_KeepsPiecesOutOfStockAndCanBeRepeated()
    {
        var product = Product(quantity: 10);
        var reservation = NewReservation();
        reservation.SetQuantity(product, 3, _now);

        reservation.Confirm(_now.AddMinutes(1));
        reservation.Confirm(_now.AddMinutes(2));

        reservation.Status.Should().Be(ReservationStatus.Confirmed);
        reservation.UpdatedAt.Should().Be(_now.AddMinutes(1));
        product.Quantity.Should().Be(7);
    }

    [Fact]
    public void ConfirmedReservation_CannotBeChangedOrReleased()
    {
        var product = Product(quantity: 10);
        var reservation = NewReservation();
        reservation.SetQuantity(product, 3, _now);
        reservation.Confirm(_now);

        var set = reservation.SetQuantity(product, 1, _now);
        var release = reservation.Release([product]);

        new[] { set, release }.Should().AllSatisfy(result => result.FirstError.Code.Should().Be("Reservation.Confirmed"));
        product.Quantity.Should().Be(7);
    }

    private static Reservation NewReservation() => Reservation.Create(ReservationId.Create(Guid.NewGuid()), _now);

    private static Product Product(int quantity = 10) => Domain.Products.Product.Create("Book", "Books", 100m, quantity).Value;
}
