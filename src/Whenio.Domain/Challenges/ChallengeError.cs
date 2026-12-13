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
    
    public static readonly ChallengeError InvalidFrameSecond = new(
        "Frame second must be greater than or equal to 0",
        "Challenge.InvalidFrameSecond",
        ErrorType.Validation);
}