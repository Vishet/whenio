using Carter;
using SharedKernel.Application.Messaging;
using Whenio.Api.Extensions;
using Whenio.Application.Matches.Queries;

namespace Whenio.Api.Modules;

public sealed class MatchModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/matches").WithTags(Tags.Matches);
    }
    
    private static async Task<IResult> GetMatches(
        IQueryHandler<GetMatchesQuery, List<MatchResponse>> handler)
    {
        var result = await handler.HandleAsync(new GetMatchesQuery());
        
        return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblemDetails();
    }
}