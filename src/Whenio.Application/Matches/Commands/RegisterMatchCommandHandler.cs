using FluentResults;
using SharedKernel.Application.DTOs;
using SharedKernel.Application.Messaging;
using Whenio.Application.Data;
using Whenio.Domain.Matches;

namespace Whenio.Application.Matches.Commands;

internal sealed class RegisterMatchCommandHandler(IAppDbContext dbContext) 
    : ICommandHandler<RegisterMatchCommand, CreateCommandResponse>
{
    public async Task<Result<CreateCommandResponse>> HandleAsync(
        RegisterMatchCommand command, CancellationToken cancellationToken = default)
    {
        var match = Match.Create(command.PlayerId!.Value, command.Score!.Value);
        
        if (match.IsFailed)
        {
            return match.ToResult();
        }
        
        dbContext.Matches.Add(match.Value);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new CreateCommandResponse(match.Value.Id);
    }
}