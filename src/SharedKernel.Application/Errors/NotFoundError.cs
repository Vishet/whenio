namespace SharedKernel.Application.Errors;

public sealed class NotFoundError<T>(Guid id) : 
    Error(
        $"{typeof(T).Name} with id {id} was not found",
        $"{typeof(T).Name}.NotFound",
        ErrorType.NotFound)
    where T : Entity;