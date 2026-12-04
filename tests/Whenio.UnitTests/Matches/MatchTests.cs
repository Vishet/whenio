using Shouldly;
using Whenio.Domain.Matches;

namespace Whenio.UnitTests.Matches;

public sealed class MatchTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(120)]
    public void Creation_Should_ReturnFailure_When_InvalidScore(int score)
    {
        // Arrange
        var playerId = Guid.NewGuid();

        // Act
        var result = Match.Create(playerId, score);

        // Assert
        result.IsFailed.ShouldBeTrue();
        var error = result.Errors.OfType<MatchError>().Single();
        error.ShouldBe(MatchError.InvalidScore);
    }
    
    [Fact]
    public void Creation_Should_ReturnSuccess_When_ValidScore()
    {
        // Arrange
        var playerId = Guid.NewGuid();
        const int score = 50;

        // Act
        var result = Match.Create(playerId, score);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var match = result.Value;
        match.PlayerId.ShouldBe(playerId);
        match.Score.ShouldBe(score);
    }
}