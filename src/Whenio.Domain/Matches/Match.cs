using FluentResults;
using SharedKernel;

namespace Whenio.Domain.Matches;

public sealed class Match : Entity
{
    public Guid PlayerId { get; private set; }
    public int Score { get; private set; }
    
    private Match() {}

    public static Result<Match> Create(Guid playerId, int score)
    {
        if (score is < 0 or > 100)
        {
            return MatchError.InvalidScore;
        }
        
        return new Match
        {
            PlayerId = playerId,
            Score = score
        };
    }
}