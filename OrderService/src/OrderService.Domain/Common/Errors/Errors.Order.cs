using ErrorOr;

namespace OrderService.Domain.Common.Errors;

public static partial class Errors
{
    public static class Order
    {
        public static Error NotFound => Error.NotFound(
            code: "Order.NotFound",
            description: "Order was not found.");
    }
}
