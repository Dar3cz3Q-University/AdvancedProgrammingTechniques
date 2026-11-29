using System.Globalization;
using ErrorOr;
using ProductService.Domain.Products;

namespace ProductService.Domain.Common.Errors;

public static partial class Errors
{
    public static class Product
    {
        public static Error NotFound => Error.NotFound(
            code: "Product.NotFound",
            description: "Product was not found.");

        public static Error InvalidNameLength => Error.Validation(
            code: "Name",
            description: string.Create(
                CultureInfo.InvariantCulture,
                $"Name must be between {ProductRules.MinNameLength} and {ProductRules.MaxNameLength} characters long."));

        public static Error InvalidNameCharacters => Error.Validation(
            code: "Name",
            description: "Name can contain only letters and digits.");

        public static Error UnknownCategory => Error.Validation(
            code: "Category",
            description: $"Category must be one of: {string.Join(", ", Enum.GetNames<ProductCategory>())}.");

        public static Error InvalidPricePrecision => Error.Validation(
            code: "Price",
            description: "Price can have at most 2 decimal places.");

        public static Error NegativeQuantity => Error.Validation(
            code: "Quantity",
            description: "Quantity must be greater than or equal to 0.");

        public static Error PriceOutOfRange(ProductCategory category)
        {
            var (min, max) = ProductRules.GetPriceRange(category);

            return Error.Validation(
                code: "Price",
                description: string.Create(
                    CultureInfo.InvariantCulture,
                    $"Price for category {category} must be between {min} and {max} PLN."));
        }

        public static Error NameForbidden(string phrase) => Error.Validation(
            code: "Name",
            description: $"Name contains the forbidden phrase '{phrase}'.");

        public static Error OutOfStock => Error.Conflict(
            code: "Product.OutOfStock",
            description: "There are not enough pieces of the product in stock.");

        public static Error NameTaken(string name) => Error.Conflict(
            code: "Product.NameTaken",
            description: $"Product with name '{name}' already exists.");
    }
}
