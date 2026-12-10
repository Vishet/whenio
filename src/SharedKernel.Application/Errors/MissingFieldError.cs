using SharedKernel.Application.Messaging;

namespace SharedKernel.Application.Errors;

public sealed class MissingFieldError<T>(string fieldName) : 
    Error(
        $"{fieldName} is required",
        $"{typeof(T).Name}.{fieldName}Required",
        ErrorType.Validation)
{
    
}