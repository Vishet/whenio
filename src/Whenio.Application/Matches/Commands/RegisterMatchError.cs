using SharedKernel;

namespace Whenio.Application.Matches.Commands;

public sealed class RegisterMatchError : Error
{
    private RegisterMatchError(string message, string code, ErrorType type)
        : base(message, code, type)
    {
        
    }

    public static readonly RegisterMatchError PlayerIdRequired = new(
        "PlayerId is required",
        "RegisterMatch.PlayerIdRequired",
        ErrorType.Validation);

    public static readonly RegisterMatchError ScoreRequired = new(
        "Score is required",
        "RegisterMatch.ScoreRequired",
        ErrorType.Validation);
}