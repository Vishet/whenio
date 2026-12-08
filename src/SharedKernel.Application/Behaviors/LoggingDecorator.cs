using FluentResults;
using Microsoft.Extensions.Logging;
using SharedKernel.Application.Messaging;

namespace SharedKernel.Application.Behaviors;

internal static partial class LoggingDecorator
{
    private const string CommandType = "command";
    private const string QueryType = "query";
    
    [LoggerMessage(
        Level = LogLevel.Information, 
        Message = "Executing {Type} {Name}")]
    private static partial void LogExecuting(ILogger logger, string type, string name);
    
    [LoggerMessage(
        Level = LogLevel.Information, 
        Message = "Executed {Type} {Name}")]
    private static partial void LogExecuted(ILogger logger, string type, string name);
    
    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Error executing {Type} {Name} with {message}")]
    private static partial void LogError(ILogger logger, string type, string name, string message);

    internal sealed class CommandHandler<TCommand, TResponse>(
        ICommandHandler<TCommand, TResponse> innerHandler,
        ILogger<ICommandHandler<TCommand, TResponse>> logger) : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        private static readonly string CommandName = typeof(TCommand).Name;

        public async Task<Result<TResponse>> HandleAsync(
            TCommand command, CancellationToken cancellationToken = default)
        {
            LogExecuting(logger, CommandType, CommandName);

            var result = await innerHandler.HandleAsync(command, cancellationToken);

            LogResult(logger, CommandType, CommandName, result);

            return result;
        }
    }
    
    internal sealed class CommandHandler<TCommand>(
        ICommandHandler<TCommand> innerHandler,
        ILogger<ICommandHandler<TCommand>> logger) : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        private static readonly string CommandName = typeof(TCommand).Name;

        public async Task<Result> HandleAsync(
            TCommand command, CancellationToken cancellationToken = default)
        {
            LogExecuting(logger, CommandType, CommandName);

            var result = await innerHandler.HandleAsync(command, cancellationToken);

            LogResult(logger, CommandType, CommandName, result);

            return result;
        }
    }
    
    internal sealed class QueryHandler<TQuery, TResponse>(
        IQueryHandler<TQuery, TResponse> innerHandler,
        ILogger<IQueryHandler<TQuery, TResponse>> logger) : IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        private static readonly string QueryName = typeof(TQuery).Name;

        public async Task<Result<TResponse>> HandleAsync(
            TQuery query, CancellationToken cancellationToken = default)
        {
            LogExecuting(logger, QueryType, QueryName);

            var result = await innerHandler.HandleAsync(query, cancellationToken);

            LogResult(logger, QueryType, QueryName, result);

            return result;
        }
    }
    
    private static void LogResult(ILogger logger, string type, string name, ResultBase result)
    {
        if (result.IsSuccess)
            LogExecuted(logger, type, name);
        else
            LogError(logger, type, name, GetErrorMessage(result.Errors));
    }
    
    private static string GetErrorMessage(IReadOnlyList<IError> rawErrors)
    {
        if (rawErrors.Count == 0)
        {
            return string.Empty;
        }

        var message = "error: ";
        
        var errors = rawErrors.OfType<Error>().ToArray();

        if (errors.Length == 0)
        {
            return message + rawErrors[0].Message;
        }

        message += errors[0].Code;
        
        if (errors.Length > 1)
        {
            message += $" and {errors.Length - 1} more error(s)";
        }

        return message;
    }
}