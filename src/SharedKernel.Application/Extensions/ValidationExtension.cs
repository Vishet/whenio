using FluentValidation;

namespace SharedKernel.Application.Extensions;

public static class ValidationExtensions
{
    public static IRuleBuilderOptions<T, TProperty> WithError<T, TProperty>(
        this IRuleBuilderOptions<T, TProperty> rule,
        Error error)
    {
        return rule
            .WithErrorCode(error.Code)
            .WithMessage(error.Message);
    }

    public static IRuleBuilderOptions<T, TProperty> WithMissingFieldError<T, TProperty>(
        this IRuleBuilderOptions<T, TProperty> rule)
    {
        rule.Configure(r =>
        {
            var fieldName = r.PropertyName;
            var scope = typeof(T).Name.Replace("Command", string.Empty);
            
            var errorCode = $"{scope}.{fieldName}Required";
            var message = $"{fieldName} is required";
            
            r.Current.ErrorCode = errorCode;
            r.Current.SetErrorMessage(message);
        });
        
        return rule;
    }
}