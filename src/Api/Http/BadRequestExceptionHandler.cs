using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace TouristItineraries.Api.Http;

public sealed class BadRequestExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not BadHttpRequestException badRequest)
        {
            return false;
        }

        httpContext.Response.StatusCode = badRequest.StatusCode;
        var problem = new ProblemDetails
        {
            Title = "Bad Request",
            Detail = badRequest.Message,
            Status = badRequest.StatusCode
        };
        if (badRequest.InnerException is JsonException { Path: { Length: > 1 } field })
        {
            problem.Detail = $"The JSON value at '{field}' is invalid.";
            problem.Extensions["errors"] = new[] { new { code = "request.invalid_json", field, message = problem.Detail } };
        }

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problem
        });
    }
}
