using System.Net;
using System.Text.Json;
using Refit;

namespace AdvancedApp.Api.IntegrationTests.Common;

public sealed record ProblemResponse(HttpStatusCode Status, string? ErrorCode, IReadOnlyDictionary<string, string[]> Errors)
{
    public static ProblemResponse From(IApiResponse response)
    {
        Assert.True(response.HasResponseError(out var error));
        Assert.NotNull(error.Content);

        using var document = JsonDocument.Parse(error.Content);
        var root = document.RootElement;

        var errorCode = root.TryGetProperty("errorCode", out var code) ? code.GetString() : null;
        var errors = root.TryGetProperty("errors", out var fields)
            ? fields.EnumerateObject().ToDictionary(
                field => field.Name,
                field => field.Value.EnumerateArray().Select(message => message.GetString()!).ToArray())
            : [];

        return new ProblemResponse(error.StatusCode, errorCode, errors);
    }
}
