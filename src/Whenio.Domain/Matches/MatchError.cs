using SharedKernel;

namespace Whenio.Domain.Matches;

public sealed class MatchError : Error
{
    private MatchError(string message, string code, ErrorType type)
        : base(message, code, type) {}

    public static readonly MatchError InvalidGuessedSecond = new(
        "Guessed second must be between 0 and the challenge duration",
        "Match.InvalidGuessedSecond",
        ErrorType.Validation);

    public static readonly MatchError DuplicateAttempt = new(
        "Player has already submitted an attempt for this challenge",
        "Match.DuplicateAttempt",
        ErrorType.Conflict);
}