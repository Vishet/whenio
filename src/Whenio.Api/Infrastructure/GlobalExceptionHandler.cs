using Microsoft.AspNetCore.Diagnostics;
using SharedKernel;
using Whenio.Api.Extensions;
using Error = SharedKernel.Error;

namespace Whenio.Api.Infrastructure;

public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not BadHttpRequestException)
        {
            logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);
        }

        var error = exception switch
        {
            BadHttpRequestException => new Error(
                exception.Message, "BadRequest", ErrorType.Validation),
            _ => new Error(
                environment.IsDevelopment()
                    ? exception.Message
                    : "An unexpected error occurred.",
                "Unknown",
                ErrorType.Internal)
        };

        var problemDetails = error.ToProblemDetails();
        httpContext.Response.StatusCode = problemDetails.StatusCode;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}