using Carter;

namespace Whenio.Api.Modules;

public sealed class MatchModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/matches").WithTags(Tags.Matches);
    }
}