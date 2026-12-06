using FluentResults;
using SharedKernel;

namespace Whenio.Api.Extensions;

public static class ResultExtensions
{
    public static IResult ToProblemDetails(this Result result)
    {
        return CreateProblemDetails(result.Errors);
    }
    
    public static IResult ToProblemDetails<T>(this Result<T> result)
    {
        return CreateProblemDetails(result.Errors);
    }
    
    private static IResult CreateProblemDetails(IReadOnlyList<IError> errors)
    {
        if (errors.Count == 0)
        {
            return Results.Ok();
        }
        
        var errorType = GetErrorType(errors[0]);
        var statusCode = errorType switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };
        
        return Results.Problem(
            detail: errors[0].Message,
            statusCode: statusCode,
            title: GetErrorCode(errors[0]),
            type: errorType.ToString(),
            extensions: new Dictionary<string, object?>
            {
                { "errors",
                    errors.Select(e => new
                    {
                        message = e.Message,
                        code = GetErrorCode(e),
                        type = GetErrorType(e).ToString()
                    })
                }
            });
    }
    
    private static ErrorType GetErrorType(IError error)
    {
        return error.Metadata
            .TryGetValue("ErrorType", out var errorType) && errorType is ErrorType 
                   type ? type : ErrorType.Unknown;
    }
    
    private static string GetErrorCode(IError error)
    {
        return error.Metadata
            .TryGetValue("ErrorCode", out var errorCode) && errorCode is string 
                   code ? code : "Unknown";
    }
}