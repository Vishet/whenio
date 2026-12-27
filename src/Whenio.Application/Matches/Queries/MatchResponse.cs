namespace Whenio.Application.Matches.Queries;

public sealed record MatchResponse(
    Guid Id,
    Guid PlayerId,
    Guid ChallengeId,
    int GuessedSecond,
    int Score,
    int TargetSecond);