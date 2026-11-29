using ErrorOr;
using ShoppingCart.Domain.Carts;

namespace ShoppingCart.Domain.Common.Errors;

public static partial class Errors
{
    public static class Cart
    {
        public static Error NotFound => Error.NotFound(
            code: "Cart.NotFound",
            description: "Cart was not found.");

        public static Error ItemNotFound => Error.NotFound(
            code: "Cart.ItemNotFound",
            description: "The product is not in the cart.");

        public static Error Empty => Error.Conflict(
            code: "Cart.Empty",
            description: "An empty cart cannot be checked out.");

        public static Error NotOpen(CartStatus status) => Error.Conflict(
            code: "Cart.NotOpen",
            description: $"Only an open cart can be changed. Current status: {status}.");
    }
}
