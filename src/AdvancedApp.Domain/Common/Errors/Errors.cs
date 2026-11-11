using ErrorOr;

namespace AdvancedApp.Domain.Common.Errors;

public static partial class Errors
{
    public static class General
    {
        public static Error Unexpected => Error.Unexpected(
            code: "General.Unexpected",
            description: "An unexpected error occurred.");
    }
}
