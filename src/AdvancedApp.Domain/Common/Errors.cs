using ErrorOr;

namespace AdvancedApp.Domain.Common;

public static partial class Errors
{
    public static class General
    {
        public static Error Unexpected => Error.Unexpected(
            code: "General.Unexpected",
            description: "An unexpected error occurred.");
    }
}
