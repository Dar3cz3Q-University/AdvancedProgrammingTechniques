using ErrorOr;

namespace Shared.Domain.Errors;

public static class CommonErrors
{
    public static Error Unexpected => Error.Unexpected(
        code: "General.Unexpected",
        description: "An unexpected error occurred.");

    public static Error ConcurrentModification => Error.Conflict(
        code: "General.ConcurrentModification",
        description: "The resource kept changing at the same time. Reload it and try again.");
}
