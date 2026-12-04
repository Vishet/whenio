using FluentResults;
using SharedKernel;

namespace Whenio.Domain;

public sealed class Match : Entity
{
    public Guid PlayerId { get; private set; }
    public int Score { get; private set; }
    
    private Match() {}

    public static Result<Match> Create(Guid playerId, int score)
    {
        return new Match
        {
            PlayerId = playerId,
            Score = score
        };
    }
}