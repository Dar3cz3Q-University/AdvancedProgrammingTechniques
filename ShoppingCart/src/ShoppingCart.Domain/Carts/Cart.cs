using ErrorOr;
using Shared.Domain.Models;
using ShoppingCart.Domain.Carts.ValueObjects;
using ShoppingCart.Domain.Common.Errors;

namespace ShoppingCart.Domain.Carts;

public sealed class Cart : Entity<CartId>
{
    private readonly List<CartItem> _items = [];

    private Cart(CartId id, Guid userId, DateTimeOffset createdAt)
        : base(id)
    {
        UserId = userId;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
        Status = CartStatus.Open;
    }

    public Guid UserId { get; private set; }

    public CartStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    // Set by every change, so the cart row changes even when only its items do; see CartConfiguration.
    public DateTimeOffset UpdatedAt { get; private set; }

    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

    public decimal Total => _items.Sum(item => item.Subtotal);

    public static Cart Create(Guid userId, DateTimeOffset now) =>
        new(CartId.CreateUnique(), userId, now.ToUniversalTime());

    public ErrorOr<Success> AddItem(Guid productId, string name, decimal unitPrice, DateTimeOffset now)
    {
        var open = EnsureOpen();

        if (open.IsError)
        {
            return open.Errors;
        }

        var item = FindItem(productId);

        if (item is null)
        {
            _items.Add(new CartItem(productId, name, unitPrice));
        }
        else
        {
            item.Increase();
        }

        Touch(now);

        return Result.Success;
    }

    public ErrorOr<Success> RemoveItem(Guid productId, DateTimeOffset now)
    {
        var open = EnsureOpen();

        if (open.IsError)
        {
            return open.Errors;
        }

        var item = FindItem(productId);

        if (item is null)
        {
            return Errors.Cart.ItemNotFound;
        }

        item.Decrease();

        if (item.Quantity == 0)
        {
            _items.Remove(item);
        }

        Touch(now);

        return Result.Success;
    }

    public ErrorOr<Success> CheckOut(DateTimeOffset now)
    {
        var open = EnsureOpen();

        if (open.IsError)
        {
            return open.Errors;
        }

        if (_items.Count == 0)
        {
            return Errors.Cart.Empty;
        }

        Status = CartStatus.CheckedOut;
        Touch(now);

        return Result.Success;
    }

    private ErrorOr<Success> EnsureOpen() =>
        Status == CartStatus.Open ? Result.Success : Errors.Cart.NotOpen(Status);

    private CartItem? FindItem(Guid productId) => _items.Find(item => item.ProductId == productId);

    private void Touch(DateTimeOffset now) => UpdatedAt = now.ToUniversalTime();
}
