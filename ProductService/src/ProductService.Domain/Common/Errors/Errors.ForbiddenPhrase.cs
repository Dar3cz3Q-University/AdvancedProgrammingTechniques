using System.Globalization;
using ErrorOr;
using ProductService.Domain.Products;

namespace ProductService.Domain.Common.Errors;

public static partial class Errors
{
    public static class ForbiddenPhrase
    {
        public static Error NotFound => Error.NotFound(
            code: "ForbiddenPhrase.NotFound",
            description: "Forbidden phrase was not found.");

        public static Error InvalidText => Error.Validation(
            code: "Text",
            description: string.Create(
                CultureInfo.InvariantCulture,
                $"Text must have between 1 and {ProductRules.MaxNameLength} characters and contain only letters and digits."));

        public static Error AlreadyExists(string text) => Error.Conflict(
            code: "ForbiddenPhrase.AlreadyExists",
            description: $"Forbidden phrase '{text}' already exists.");
    }
}
