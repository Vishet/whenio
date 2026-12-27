namespace Whenio.Application.Challenges.Queries;

public sealed record ChallengeResponse(
    Guid Id,
    string Title,
    bool Daily,
    string FrameUrl,
    int DurationSeconds);