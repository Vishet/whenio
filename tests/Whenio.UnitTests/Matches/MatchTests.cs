using Shouldly;
using Whenio.Domain.Challenges;
using Whenio.Domain.Matches;

namespace Whenio.UnitTests.Matches;

public sealed class MatchTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(301)]
    public void Creation_Should_ReturnFailure_When_InvalidGuessedSecond(int guessedSecond)
    {
        // Arrange
        var playerId = Guid.NewGuid();
        var challenge = Challenge.Create("Test", true, Guid.NewGuid(), 30, 300).Value;

        // Act
        var result = Match.Create(playerId, challenge, guessedSecond);

        // Assert
        result.IsFailed.ShouldBeTrue();
        var error = result.Errors.OfType<MatchError>().Single();
        error.ShouldBe(MatchError.InvalidGuessedSecond);
    }

    [Theory]
    [InlineData(30, 300, 30, 100)]
    [InlineData(30, 300, 45, 80)]
    [InlineData(30, 300, 60, 60)]
    [InlineData(30, 300, 105, 0)]
    [InlineData(30, 300, 200, 0)]
    [InlineData(10, 60, 13, 80)]
    [InlineData(0, 1, 1, 0)]
    public void Creation_Should_CalculateProportionalScore_When_ValidGuess(
        int frameSecond,
        int durationSeconds,
        int guessedSecond,
        int expectedScore)
    {
        // Arrange
        var playerId = Guid.NewGuid();
        var challenge = Challenge.Create(
            "Test",
            true,
            Guid.NewGuid(),
            frameSecond,
            durationSeconds).Value;

        // Act
        var result = Match.Create(playerId, challenge, guessedSecond);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var match = result.Value;
        match.PlayerId.ShouldBe(playerId);
        match.ChallengeId.ShouldBe(challenge.Id);
        match.GuessedSecond.ShouldBe(guessedSecond);
        match.Score.ShouldBe(expectedScore);
    }
}