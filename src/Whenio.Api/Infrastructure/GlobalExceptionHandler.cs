using FluentResults;
using Microsoft.AspNetCore.Diagnostics;
using SharedKernel;
using Whenio.Api.Extensions;
using Error = SharedKernel.Error;

namespace Whenio.Api.Infrastructure;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception,
        CancellationToken cancellationToken)
    {
        var error = exception switch
        {
            BadHttpRequestException => new Error(
                exception.Message, "BadRequest", ErrorType.Validation),
            _ => new Error(exception.Message, "Unknown", ErrorType.Internal)
        };

        var problemDetails = error.ToProblemDetails();
        httpContext.Response.StatusCode = problemDetails.StatusCode ?? 
                                          StatusCodes.Status500InternalServerError;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        
        return true;
    }
}