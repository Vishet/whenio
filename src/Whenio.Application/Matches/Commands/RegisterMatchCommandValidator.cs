using FluentValidation;
using SharedKernel.Application.Extensions;
using Whenio.Domain.Matches;

namespace Whenio.Application.Matches.Commands;

internal sealed class RegisterMatchCommandValidator : AbstractValidator<RegisterMatchCommand>
{
    public RegisterMatchCommandValidator()
    {
        RuleFor(m => m.PlayerId)
            .NotEmpty()
            .WithMissingFieldError();
        
        RuleFor(m => m.Score)
            .NotNull()
            .WithMissingFieldError()
            .InclusiveBetween(0, 100)
            .WithError(MatchError.InvalidScore);
    }
}