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

        RuleFor(m => m.ChallengeId)
            .NotEmpty()
            .WithMissingFieldError();

        RuleFor(m => m.GuessedSecond)
            .NotNull()
            .WithMissingFieldError()
            .GreaterThanOrEqualTo(0)
            .WithError(MatchError.InvalidGuessedSecond);
    }
}