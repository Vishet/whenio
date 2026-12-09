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
        var match = await dbContext.Matches
            .Where(m => m.Id == query.MatchId)
            .Select(m => new MatchResponse(m.Id, m.PlayerId, m.Score))
            .FirstOrDefaultAsync(cancellationToken);

        if (match is null)
        {
            return new NotFoundError<Match>(query.MatchId);
        }

        return match;
    }
}