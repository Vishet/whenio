namespace SharedKernel.Application.Errors;

public sealed class MissingFieldError : Error
{
    private MissingFieldError(string message, string code, ErrorType type)
        : base(message, code, type)
    {
    }

    public static MissingFieldError Create(string command, string fieldName)
    {
        var scope = command.Replace("Command", string.Empty);
        
        return new MissingFieldError(
            $"{fieldName} is required",
            $"{scope}.{fieldName}Required",
            ErrorType.Validation);
    }
}