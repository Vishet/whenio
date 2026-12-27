using SharedKernel;

namespace Whenio.Domain.Challenges;

public sealed class ChallengeError : Error
{
    private ChallengeError(string message, string code, ErrorType type)
        : base(message, code, type)
    {
        
    }
    
    public static readonly ChallengeError InvalidTitle = new(
        "Title cannot be empty",
        "Challenge.InvalidTitle",
        ErrorType.Validation);
    
    public static readonly ChallengeError InvalidDurationSeconds = new(
        "Duration seconds must be greater than 0",
        "Challenge.InvalidDurationSeconds",
        ErrorType.Validation);

    public static readonly ChallengeError InvalidFrameSecond = new(
        "Frame second must be between 0 and the challenge duration",
        "Challenge.InvalidFrameSecond",
        ErrorType.Validation);
}