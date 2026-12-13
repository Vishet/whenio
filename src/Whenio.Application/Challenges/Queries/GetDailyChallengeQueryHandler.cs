using FluentResults;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Errors;
using SharedKernel.Application.Messaging;
using Whenio.Application.Data;
using Whenio.Domain.Challenges;

namespace Whenio.Application.Challenges.Queries;

internal sealed class GetDailyChallengeQueryHandler(IAppDbContext dbContext)
    : IQueryHandler<GetDailyChallengeQuery, ChallengeResponse>
{
    public async Task<Result<ChallengeResponse>> HandleAsync(
        GetDailyChallengeQuery query, CancellationToken cancellationToken = default)
    {
        var challenge = await dbContext.Challenges
            .Where(c => c.Daily)
            .Select(c => new ChallengeResponse(c.Id, c.Title, c.Daily, c.FrameUrl))
            .FirstOrDefaultAsync(cancellationToken);

        if (challenge is null)
        {
            return new NotFoundError<Challenge>();
        }

        return Result.Ok(challenge);
    }
}