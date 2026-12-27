using FluentResults;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Errors;
using SharedKernel.Application.Messaging;
using Whenio.Application.Data;
using Whenio.Application.Matches.Queries;
using Whenio.Domain.Challenges;
using Whenio.Domain.Matches;

namespace Whenio.Application.Matches.Commands;

internal sealed class RegisterMatchCommandHandler(IAppDbContext dbContext)
    : ICommandHandler<RegisterMatchCommand, MatchResponse>
{
    public async Task<Result<MatchResponse>> HandleAsync(
        RegisterMatchCommand command, CancellationToken cancellationToken = default)
    {
        var playerId = command.PlayerId!.Value;
        var challengeId = command.ChallengeId!.Value;
        var guessedSecond = command.GuessedSecond!.Value;

        var challenge = await dbContext.Challenges
            .FirstOrDefaultAsync(c => c.Id == challengeId, cancellationToken);

        if (challenge is null)
        {
            return new NotFoundError<Challenge>(challengeId);
        }

        var alreadyAttempted = await dbContext.Matches
            .AnyAsync(
                m => m.PlayerId == playerId && m.ChallengeId == challengeId,
                cancellationToken);

        if (alreadyAttempted)
        {
            return MatchError.DuplicateAttempt;
        }

        var matchResult = Match.Create(playerId, challenge, guessedSecond);

        if (matchResult.IsFailed)
        {
            return matchResult.ToResult<MatchResponse>();
        }

        var match = matchResult.Value;
        dbContext.Matches.Add(match);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new MatchResponse(
            match.Id,
            match.PlayerId,
            match.ChallengeId,
            match.GuessedSecond,
            match.Score,
            challenge.FrameSecond);
    }
}