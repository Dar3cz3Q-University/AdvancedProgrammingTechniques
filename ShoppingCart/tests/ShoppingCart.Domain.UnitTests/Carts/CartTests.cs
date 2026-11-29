using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Domain.UnitTests.Carts;

public sealed class CartTests
{
    private static readonly DateTimeOffset Now = new(2030, 1, 15, 12, 0, 0, TimeSpan.Zero);
    private static readonly Guid Book = Guid.NewGuid();
    private static readonly Guid Phone = Guid.NewGuid();

    [Fact]
    public void Create_ReturnsEmptyOpenCartOfUser()
    {
        var userId = Guid.NewGuid();

        var cart = Cart.Create(userId, Now);

        cart.UserId.Should().Be(userId);
        cart.Status.Should().Be(CartStatus.Open);
        cart.Items.Should().BeEmpty();
        cart.Total.Should().Be(0m);
        cart.CreatedAt.Should().Be(Now);
        cart.UpdatedAt.Should().Be(Now);
    }

    [Fact]
    public void AddItem_NewProduct_AddsItemWithQuantityOne()
    {
        var cart = Cart.Create(Guid.NewGuid(), Now);

        var result = cart.AddItem(Book, "Book", 39.99m, Now.AddMinutes(1));

        result.IsError.Should().BeFalse();
        cart.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new
        {
            ProductId = Book,
            Name = "Book",
            UnitPrice = 39.99m,
            Quantity = 1,
            Subtotal = 39.99m,
        });
        cart.UpdatedAt.Should().Be(Now.AddMinutes(1));
    }

    [Fact]
    public void AddItem_ProductAlreadyInCart_IncreasesQuantityAndKeepsFirstPrice()
    {
        var cart = Cart.Create(Guid.NewGuid(), Now);
        cart.AddItem(Book, "Book", 39.99m, Now);

        cart.AddItem(Book, "Book", 45.00m, Now);

        cart.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(new { Quantity = 2, UnitPrice = 39.99m });
    }

    [Fact]
    public void Total_SumsAllItems()
    {
        var cart = Cart.Create(Guid.NewGuid(), Now);
        cart.AddItem(Book, "Book", 39.99m, Now);
        cart.AddItem(Book, "Book", 39.99m, Now);
        cart.AddItem(Phone, "Phone", 1999.00m, Now);

        cart.Total.Should().Be(2078.98m);
    }

    [Fact]
    public void RemoveItem_ProductWithQuantityAboveOne_DecreasesQuantity()
    {
        var cart = Cart.Create(Guid.NewGuid(), Now);
        cart.AddItem(Book, "Book", 39.99m, Now);
        cart.AddItem(Book, "Book", 39.99m, Now);

        var result = cart.RemoveItem(Book, Now.AddMinutes(1));

        result.IsError.Should().BeFalse();
        cart.Items.Should().ContainSingle().Which.Quantity.Should().Be(1);
        cart.UpdatedAt.Should().Be(Now.AddMinutes(1));
    }

    [Fact]
    public void RemoveItem_LastPieceOfProduct_RemovesItem()
    {
        var cart = Cart.Create(Guid.NewGuid(), Now);
        cart.AddItem(Book, "Book", 39.99m, Now);
        cart.AddItem(Phone, "Phone", 1999.00m, Now);

        cart.RemoveItem(Book, Now);

        cart.Items.Should().ContainSingle().Which.ProductId.Should().Be(Phone);
    }

    [Fact]
    public void RemoveItem_ProductNotInCart_ReturnsItemNotFoundAndChangesNothing()
    {
        var cart = Cart.Create(Guid.NewGuid(), Now);
        cart.AddItem(Book, "Book", 39.99m, Now);

        var result = cart.RemoveItem(Phone, Now.AddMinutes(1));

        result.FirstError.Code.Should().Be("Cart.ItemNotFound");
        cart.Items.Should().ContainSingle().Which.Quantity.Should().Be(1);
        cart.UpdatedAt.Should().Be(Now);
    }

    [Fact]
    public void CheckOut_CartWithItems_ChangesStatus()
    {
        var cart = Cart.Create(Guid.NewGuid(), Now);
        cart.AddItem(Book, "Book", 39.99m, Now);

        var result = cart.CheckOut(Now.AddMinutes(1));

        result.IsError.Should().BeFalse();
        cart.Status.Should().Be(CartStatus.CheckedOut);
        cart.UpdatedAt.Should().Be(Now.AddMinutes(1));
    }

    [Fact]
    public void CheckOut_EmptyCart_ReturnsEmptyAndStaysOpen()
    {
        var cart = Cart.Create(Guid.NewGuid(), Now);

        var result = cart.CheckOut(Now);

        result.FirstError.Code.Should().Be("Cart.Empty");
        cart.Status.Should().Be(CartStatus.Open);
    }

    [Fact]
    public void CheckedOutCart_CannotBeChanged()
    {
        var cart = Cart.Create(Guid.NewGuid(), Now);
        cart.AddItem(Book, "Book", 39.99m, Now);
        cart.CheckOut(Now);

        var add = cart.AddItem(Phone, "Phone", 1999.00m, Now);
        var remove = cart.RemoveItem(Book, Now);
        var checkOut = cart.CheckOut(Now);

        new[] { add, remove, checkOut }.Should().AllSatisfy(result => result.FirstError.Code.Should().Be("Cart.NotOpen"));
        cart.Items.Should().ContainSingle().Which.Quantity.Should().Be(1);
    }
}
