namespace Whenio.Application.Challenges.Queries;

public sealed record DailyChallengeResponse(
    Guid Id,
    string Title,
    bool Daily,
    string FrameUrl);