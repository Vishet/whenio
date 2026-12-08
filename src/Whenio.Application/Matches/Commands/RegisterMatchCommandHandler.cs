using FluentResults;
using SharedKernel.Application.Messaging;
using Whenio.Application.Data;
using Whenio.Domain.Matches;

namespace Whenio.Application.Matches.Commands;

internal sealed class RegisterMatchCommandHandler(IAppDbContext dbContext) 
    : ICommandHandler<RegisterMatchCommand, Guid>
{
    public async Task<Result<Guid>> HandleAsync(
        RegisterMatchCommand command, CancellationToken cancellationToken = default)
    {
        var match = Match.Create(command.PlayerId!.Value, command.Score!.Value);
        
        if (match.IsFailed)
        {
            return match.ToResult();
        }
        
        dbContext.Matches.Add(match.Value);
        await dbContext.SaveChangesAsync(cancellationToken);

        return match.Value.Id;
    }
}