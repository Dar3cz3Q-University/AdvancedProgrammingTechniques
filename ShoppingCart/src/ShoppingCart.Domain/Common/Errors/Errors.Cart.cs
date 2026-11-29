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

        public static Error InvalidQuantity => Error.Validation(
            code: "Quantity",
            description: "Quantity must be at least 1.");

        public static Error AlreadyOpen => Error.Conflict(
            code: "Cart.AlreadyOpen",
            description: "The user already has an open cart.");

        public static Error ProductNotFound => Error.NotFound(
            code: "Cart.ProductNotFound",
            description: "Product was not found.");

        public static Error ProductOutOfStock => Error.Conflict(
            code: "Cart.ProductOutOfStock",
            description: "There are not enough pieces of the product in stock.");

        public static Error StillActive => Error.Conflict(
            code: "Cart.StillActive",
            description: "The cart was changed recently and hasn't expired yet.");

        public static Error Empty => Error.Conflict(
            code: "Cart.Empty",
            description: "An empty cart cannot be checked out.");

        public static Error NotOpen(CartStatus status) => Error.Conflict(
            code: "Cart.NotOpen",
            description: $"Only an open cart can be changed. Current status: {status}.");
    }
}
