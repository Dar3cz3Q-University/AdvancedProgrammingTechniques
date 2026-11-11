using ErrorOr;

namespace Shared.Domain.Errors;

public static class CommonErrors
{
    public static Error Unexpected => Error.Unexpected(
        code: "General.Unexpected",
        description: "An unexpected error occurred.");
}
