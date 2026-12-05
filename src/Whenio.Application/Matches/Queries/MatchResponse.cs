namespace Whenio.Application.Matches.Queries;

public sealed record MatchResponse(Guid Id, Guid PlayerId, int Score);