using FluentResults;
using SharedKernel;
using Whenio.Domain.Challenges;

namespace Whenio.Domain.Matches;

public sealed class Match : Entity
{
    private const double MaxErrorRatio = 0.25;

    public Guid PlayerId { get; private set; }
    public Guid ChallengeId { get; private set; }
    public int GuessedSecond { get; private set; }
    public int Score { get; private set; }

    private Match(
        Guid id,
        Guid playerId,
        Guid challengeId,
        int guessedSecond,
        int score) : base(id)
    {
        PlayerId = playerId;
        ChallengeId = challengeId;
        GuessedSecond = guessedSecond;
        Score = score;
    }

    public static Result<Match> Create(
        Guid playerId,
        Challenge challenge,
        int guessedSecond)
    {
        if (guessedSecond < 0 || guessedSecond > challenge.DurationSeconds)
        {
            return MatchError.InvalidGuessedSecond;
        }

        var score = CalculateScore(
            challenge.FrameSecond,
            guessedSecond,
            challenge.DurationSeconds);

        return new Match(
            Guid.CreateVersion7(),
            playerId,
            challenge.Id,
            guessedSecond,
            score);
    }

    private static int CalculateScore(
        int frameSecond,
        int guessedSecond,
        int durationSeconds)
    {
        var maxError = durationSeconds * MaxErrorRatio;
        var diff = Math.Abs(guessedSecond - frameSecond);
        var normalizedError = diff / maxError;
        var rawScore = 100.0 * (1.0 - normalizedError);

        return Math.Clamp(
            (int)Math.Round(rawScore, MidpointRounding.AwayFromZero),
            0,
            100);
    }
}