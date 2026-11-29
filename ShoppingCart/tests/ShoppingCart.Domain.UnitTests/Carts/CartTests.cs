using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Domain.UnitTests.Carts;

public sealed class CartTests
{
    private static readonly DateTimeOffset _now = new(2030, 1, 15, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid _book = Guid.NewGuid();
    private static readonly Guid _phone = Guid.NewGuid();

    [Fact]
    public void Create_ReturnsEmptyOpenCartOfUser()
    {
        var userId = Guid.NewGuid();

        var cart = Cart.Create(userId, _now);

        cart.UserId.Should().Be(userId);
        cart.Status.Should().Be(CartStatus.Open);
        cart.Items.Should().BeEmpty();
        cart.Total.Should().Be(0m);
        cart.CreatedAt.Should().Be(_now);
        cart.UpdatedAt.Should().Be(_now);
    }

    [Fact]
    public void AddItem_NewProduct_AddsItemWithQuantityOne()
    {
        var cart = Cart.Create(Guid.NewGuid(), _now);

        var result = cart.AddItem(_book, "Book", 39.99m, _now.AddMinutes(1));

        result.IsError.Should().BeFalse();
        cart.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            ProductId = _book,
            Name = "Book",
            UnitPrice = 39.99m,
            Quantity = 1,
            Subtotal = 39.99m,
        });
        cart.UpdatedAt.Should().Be(_now.AddMinutes(1));
    }

    [Fact]
    public void AddItem_ProductAlreadyInCart_IncreasesQuantityAndKeepsFirstPrice()
    {
        var cart = Cart.Create(Guid.NewGuid(), _now);
        cart.AddItem(_book, "Book", 39.99m, _now);

        cart.AddItem(_book, "Book", 45.00m, _now);

        cart.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Quantity = 2, UnitPrice = 39.99m });
    }

    [Fact]
    public void Total_SumsAllItems()
    {
        var cart = Cart.Create(Guid.NewGuid(), _now);
        cart.AddItem(_book, "Book", 39.99m, _now);
        cart.AddItem(_book, "Book", 39.99m, _now);
        cart.AddItem(_phone, "Phone", 1999.00m, _now);

        cart.Total.Should().Be(2078.98m);
    }

    [Fact]
    public void RemoveItem_ProductWithQuantityAboveOne_DecreasesQuantity()
    {
        var cart = Cart.Create(Guid.NewGuid(), _now);
        cart.AddItem(_book, "Book", 39.99m, _now);
        cart.AddItem(_book, "Book", 39.99m, _now);

        var result = cart.RemoveItem(_book, _now.AddMinutes(1));

        result.IsError.Should().BeFalse();
        cart.Items.Should().ContainSingle().Which.Quantity.Should().Be(1);
        cart.UpdatedAt.Should().Be(_now.AddMinutes(1));
    }

    [Fact]
    public void RemoveItem_LastPieceOfProduct_RemovesItem()
    {
        var cart = Cart.Create(Guid.NewGuid(), _now);
        cart.AddItem(_book, "Book", 39.99m, _now);
        cart.AddItem(_phone, "Phone", 1999.00m, _now);

        cart.RemoveItem(_book, _now);

        cart.Items.Should().ContainSingle().Which.ProductId.Should().Be(_phone);
    }

    [Fact]
    public void RemoveItem_ProductNotInCart_ReturnsItemNotFoundAndChangesNothing()
    {
        var cart = Cart.Create(Guid.NewGuid(), _now);
        cart.AddItem(_book, "Book", 39.99m, _now);

        var result = cart.RemoveItem(_phone, _now.AddMinutes(1));

        result.FirstError.Code.Should().Be("Cart.ItemNotFound");
        cart.Items.Should().ContainSingle().Which.Quantity.Should().Be(1);
        cart.UpdatedAt.Should().Be(_now);
    }

    [Fact]
    public void CheckOut_CartWithItems_ChangesStatus()
    {
        var cart = Cart.Create(Guid.NewGuid(), _now);
        cart.AddItem(_book, "Book", 39.99m, _now);

        var result = cart.CheckOut(_now.AddMinutes(1));

        result.IsError.Should().BeFalse();
        cart.Status.Should().Be(CartStatus.CheckedOut);
        cart.UpdatedAt.Should().Be(_now.AddMinutes(1));
    }

    [Fact]
    public void CheckOut_EmptyCart_ReturnsEmptyAndStaysOpen()
    {
        var cart = Cart.Create(Guid.NewGuid(), _now);

        var result = cart.CheckOut(_now);

        result.FirstError.Code.Should().Be("Cart.Empty");
        cart.Status.Should().Be(CartStatus.Open);
    }

    [Fact]
    public void CheckedOutCart_CannotBeChanged()
    {
        var cart = Cart.Create(Guid.NewGuid(), _now);
        cart.AddItem(_book, "Book", 39.99m, _now);
        cart.CheckOut(_now);

        var add = cart.AddItem(_phone, "Phone", 1999.00m, _now);
        var remove = cart.RemoveItem(_book, _now);
        var checkOut = cart.CheckOut(_now);

        new[] { add, remove, checkOut }.Should().AllSatisfy(result => result.FirstError.Code.Should().Be("Cart.NotOpen"));
        cart.Items.Should().ContainSingle().Which.Quantity.Should().Be(1);
    }
}
