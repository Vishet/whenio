using SharedKernel;

namespace Whenio.Domain.Matches;

public sealed class MatchError : Error
{
    private MatchError(string message, string code, ErrorType type)
        : base(message, code, type) {}

    public static readonly MatchError InvalidScore = new(
        "Score must be between 0 and 100",
        "Match.InvalidScore",
        ErrorType.Validation);
}