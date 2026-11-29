using ErrorOr;

namespace ProductService.Domain.Common.Errors;

public static partial class Errors
{
    public static class Reservation
    {
        public static Error NotFound => Error.NotFound(
            code: "Reservation.NotFound",
            description: "Reservation was not found.");

        public static Error Confirmed => Error.Conflict(
            code: "Reservation.Confirmed",
            description: "The reservation has already been confirmed and cannot be changed.");

        public static Error NegativeQuantity => Error.Validation(
            code: "Quantity",
            description: "Quantity must be greater than or equal to 0.");
    }
}
