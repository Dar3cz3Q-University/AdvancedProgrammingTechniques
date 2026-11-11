using ErrorOr;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Shared.Api.ErrorHandling;

internal static class ProblemDetailsFactoryExtensions
{
    public static ProblemDetails CreateProblemDetails(
        this ProblemDetailsFactory factory,
        HttpContext httpContext,
        Error error)
    {
        var problemDetails = factory.CreateProblemDetails(
            httpContext,
            statusCode: GetStatusCode(error.Type),
            title: error.Description);

        problemDetails.Extensions["errorCode"] = error.Code;

        return problemDetails;
    }

    private static int GetStatusCode(ErrorType errorType) => errorType switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        _ => StatusCodes.Status500InternalServerError,
    };
}
