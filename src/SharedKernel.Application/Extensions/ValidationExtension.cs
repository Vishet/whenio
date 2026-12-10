using System.Text.RegularExpressions;
using FluentValidation;
using SharedKernel.Application.Errors;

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
            
            var error = new MissingFieldError<T>(fieldName);
            
            r.Current.ErrorCode = error.Code;
            r.Current.SetErrorMessage(error.Message);
        });
        
        return rule;
    }
}