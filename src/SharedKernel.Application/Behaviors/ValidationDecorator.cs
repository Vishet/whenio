using FluentResults;
using FluentValidation;
using FluentValidation.Results;
using SharedKernel.Application.Messaging;

namespace SharedKernel.Application.Behaviors;

internal static class ValidationDecorator
{
    internal sealed class CommandHandler<TCommand, TResponse>(
        ICommandHandler<TCommand, TResponse> innerHandler,
        IEnumerable<IValidator<TCommand>> validators) : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public async Task<Result<TResponse>> HandleAsync(
            TCommand command, CancellationToken cancellationToken)
        {
            var failures = await ValidateAsync(
                command, validators, cancellationToken);

            if (failures.Length != 0)
            {
                return Result.Fail(CreateErrors(failures));
            }

            return await innerHandler.HandleAsync(command, cancellationToken);
        }
    }
    
    internal sealed class CommandHandler<TCommand>(
        ICommandHandler<TCommand> innerHandler,
        IEnumerable<IValidator<TCommand>> validators) : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        public async Task<Result> HandleAsync(
            TCommand command, CancellationToken cancellationToken)
        {
            var failures = await ValidateAsync(
                command, validators, cancellationToken);

            if (failures.Length != 0)
            {
                return Result.Fail(CreateErrors(failures));
            }

            return await innerHandler.HandleAsync(command, cancellationToken);
        }
    }

    private static async Task<ValidationFailure[]> ValidateAsync<TCommand>(
        TCommand command,
        IEnumerable<IValidator<TCommand>> validators,
        CancellationToken cancellationToken)
    {
        var validatorArray = validators.ToArray();
        if (validatorArray.Length == 0)
        {
            return [];
        }

        var context = new ValidationContext<TCommand>(command);

        var validationResults = await Task
            .WhenAll(validatorArray
                .Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToArray();

        return failures;
    }

    private static Error[] CreateErrors(ValidationFailure[] failures)
    {
        return Array.ConvertAll(failures, f =>
            new Error(f.ErrorMessage, f.ErrorCode, ErrorType.Validation));
    }
}