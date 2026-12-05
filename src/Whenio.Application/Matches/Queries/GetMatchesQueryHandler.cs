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
        var matches = await dbContext.Matches
            .Select(m => new MatchResponse(m.Id, m.PlayerId, m.Score))
            .ToListAsync(cancellationToken);

        return matches;
    }
}