using Carter;
using Microsoft.AspNetCore.Http.HttpResults;
using SharedKernel.Application.Messaging;
using Whenio.Api.Extensions;
using Whenio.Application.Matches.Commands;
using Whenio.Application.Matches.Queries;

namespace Whenio.Api.Modules;

public sealed class MatchModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/matches").WithTags(Tags.Matches);

        group.MapGet("/{matchId:guid}", GetMatch)
            .WithName(nameof(GetMatch))
            .ProducesProblem(StatusCodes.Status404NotFound);
        
        group.MapGet("/", GetMatches).WithName(nameof(GetMatches));

        group.MapPost("/", RegisterMatch)
            .WithName(nameof(RegisterMatch))
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
    
    private static async Task<Results<Ok<MatchResponse>, ProblemHttpResult>> GetMatch(
        Guid matchId,
        IQueryHandler<GetMatchQuery, MatchResponse> handler)
    {
        var result = await handler.HandleAsync(new GetMatchQuery(matchId));
        
        return result.IsSuccess ? TypedResults.Ok(result.Value) : result.ToProblemDetails();
    }
    
    private static async Task<Results<Ok<List<MatchResponse>>, ProblemHttpResult>> GetMatches(
        IQueryHandler<GetMatchesQuery, List<MatchResponse>> handler)
    {
        var result = await handler.HandleAsync(new GetMatchesQuery());
        
        return result.IsSuccess ? TypedResults.Ok(result.Value) : result.ToProblemDetails();
    }
    
    private static async Task<Results<
        CreatedAtRoute<MatchResponse>, ProblemHttpResult>> RegisterMatch(
            RegisterMatchCommand command,
            ICommandHandler<RegisterMatchCommand, MatchResponse> handler)
    {
        var result = await handler.HandleAsync(command);
        
        return result.IsSuccess ? 
            TypedResults.CreatedAtRoute(
                value: result.Value,
                routeName: nameof(GetMatch),
                routeValues: new { matchId = result.Value.Id }) 
            : result.ToProblemDetails();
    }
}