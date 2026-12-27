using FluentResults;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Messaging;
using Whenio.Application.Data;

namespace Whenio.Application.Matches.Queries;

internal sealed class GetMatchesQueryHandler(IAppDbContext dbContext)
    : IQueryHandler<GetMatchesQuery, List<MatchResponse>>
{
    public async Task<Result<List<MatchResponse>>> HandleAsync(
        GetMatchesQuery query, CancellationToken cancellationToken = default)
    {
        var matches = await (
            from m in dbContext.Matches
            join c in dbContext.Challenges on m.ChallengeId equals c.Id
            select new MatchResponse(
                m.Id,
                m.PlayerId,
                m.ChallengeId,
                m.GuessedSecond,
                m.Score,
                c.FrameSecond))
            .ToListAsync(cancellationToken);

        return matches;
    }
}