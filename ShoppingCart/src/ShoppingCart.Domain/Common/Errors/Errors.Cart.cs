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

        public static Error AlreadyOpen => Error.Conflict(
            code: "Cart.AlreadyOpen",
            description: "The user already has an open cart.");

        public static Error ProductNotFound => Error.NotFound(
            code: "Cart.ProductNotFound",
            description: "Product was not found.");

        public static Error ProductOutOfStock => Error.Conflict(
            code: "Cart.ProductOutOfStock",
            description: "There are no more pieces of the product available.");

        public static Error ConcurrentModification => Error.Conflict(
            code: "Cart.ConcurrentModification",
            description: "The cart kept changing at the same time. Reload it and try again.");

        public static Error Empty => Error.Conflict(
            code: "Cart.Empty",
            description: "An empty cart cannot be checked out.");

        public static Error NotOpen(CartStatus status) => Error.Conflict(
            code: "Cart.NotOpen",
            description: $"Only an open cart can be changed. Current status: {status}.");
    }
}
