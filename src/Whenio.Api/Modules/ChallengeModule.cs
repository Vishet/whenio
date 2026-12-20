using Carter;
using Microsoft.AspNetCore.Http.HttpResults;
using SharedKernel.Application.Messaging;
using Whenio.Api.Extensions;
using Whenio.Application.Challenges.Queries;

namespace Whenio.Api.Modules;

public sealed class ChallengeModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/challenges").WithTags(Tags.Challenges);

        group.MapGet("/daily", GetDailyChallenge)
            .WithName(nameof(GetDailyChallenge))
            .ProducesProblem(StatusCodes.Status404NotFound);
    }
    
    private static async Task<Results<Ok<ChallengeResponse>, ProblemHttpResult>> GetDailyChallenge(
        IQueryHandler<GetDailyChallengeQuery, ChallengeResponse> handler)
    {
        var result = await handler.HandleAsync(new GetDailyChallengeQuery());
        
        return result.IsSuccess ? TypedResults.Ok(result.Value) : result.ToProblemDetails();
    }
}