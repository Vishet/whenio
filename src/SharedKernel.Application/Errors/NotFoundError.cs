namespace SharedKernel.Application.Errors;

public sealed class NotFoundError<T> : Error
    where T : Entity
{
    public NotFoundError(Guid id) : base(
        $"{typeof(T).Name} with id {id} was not found",
        $"{typeof(T).Name}.NotFound",
        ErrorType.NotFound)
    {
        
    }
    
    public NotFoundError() : base(
        $"{typeof(T).Name} was not found",
        $"{typeof(T).Name}.NotFound",
        ErrorType.NotFound)
    {
        
    }
    
}