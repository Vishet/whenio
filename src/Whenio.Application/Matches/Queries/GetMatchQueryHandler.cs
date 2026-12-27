using FluentResults;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application;
using SharedKernel.Application.Errors;
using SharedKernel.Application.Messaging;
using Whenio.Application.Data;
using Whenio.Domain.Matches;

namespace Whenio.Application.Matches.Queries;

internal sealed class GetMatchQueryHandler(IAppDbContext dbContext)
    : IQueryHandler<GetMatchQuery, MatchResponse>
{
    public async Task<Result<MatchResponse>> HandleAsync(
        GetMatchQuery query, CancellationToken cancellationToken = default)
    {
        var match = await (
            from m in dbContext.Matches
            join c in dbContext.Challenges on m.ChallengeId equals c.Id
            where m.Id == query.MatchId
            select new MatchResponse(
                m.Id,
                m.PlayerId,
                m.ChallengeId,
                m.GuessedSecond,
                m.Score,
                c.FrameSecond))
            .FirstOrDefaultAsync(cancellationToken);

        if (match is null)
        {
            return new NotFoundError<Match>(query.MatchId);
        }

        return match;
    }
}