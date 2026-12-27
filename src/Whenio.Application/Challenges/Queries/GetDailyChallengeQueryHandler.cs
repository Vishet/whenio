using FluentResults;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Errors;
using SharedKernel.Application.Messaging;
using Whenio.Application.Data;
using Whenio.Application.Storage;
using Whenio.Domain.Challenges;

namespace Whenio.Application.Challenges.Queries;

internal sealed class GetDailyChallengeQueryHandler(
    IAppDbContext dbContext, IBlobService blobService)
    : IQueryHandler<GetDailyChallengeQuery, ChallengeResponse>
{
    public async Task<Result<ChallengeResponse>> HandleAsync(
        GetDailyChallengeQuery query, CancellationToken cancellationToken = default)
    {
        var challenge = await dbContext.Challenges
            .Where(c => c.Daily)
            .FirstOrDefaultAsync(cancellationToken);
        
        if (challenge is null)
        {
            return new NotFoundError<Challenge>();
        }

        var frameUrl = blobService.GetUrl(challenge.FrameId);
        var response = new ChallengeResponse(
            challenge.Id,
            challenge.Title,
            challenge.Daily,
            frameUrl,
            challenge.DurationSeconds);

        return Result.Ok(response);
    }
}