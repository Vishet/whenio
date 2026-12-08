using Carter;
using Microsoft.AspNetCore.Http.HttpResults;
using SharedKernel.Application.Messaging;
using Whenio.Api.Extensions;
using Whenio.Application.Matches.Queries;

namespace Whenio.Api.Modules;

public sealed class MatchModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/matches").WithTags(Tags.Matches);

        group.MapGet("/", GetMatches).WithName(nameof(GetMatches));
    }
    
    private static async Task<Results<Ok<List<MatchResponse>>, ProblemHttpResult>> GetMatches(
        IQueryHandler<GetMatchesQuery, List<MatchResponse>> handler)
    {
        var result = await handler.HandleAsync(new GetMatchesQuery());
        
        return result.IsSuccess ? TypedResults.Ok(result.Value) : result.ToProblemDetails();
    }
}