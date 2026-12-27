using Shouldly;
using Whenio.Domain.Challenges;

namespace Whenio.UnitTests.Challenges;

public sealed class ChallengeTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(-120)]
    [InlineData(301)]
    public void Creation_Should_ReturnFailure_When_InvalidFrameSecond(int frameSecond)
    {
        // Act
        var result = Challenge.Create(
            "Test Challenge",
            true,
            Guid.CreateVersion7(),
            frameSecond,
            300);

        // Assert
        result.IsFailed.ShouldBeTrue();
        var error = result.Errors.OfType<ChallengeError>().Single();
        error.ShouldBe(ChallengeError.InvalidFrameSecond);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Creation_Should_ReturnFailure_When_InvalidDurationSeconds(int durationSeconds)
    {
        // Act
        var result = Challenge.Create(
            "Test Challenge",
            true,
            Guid.CreateVersion7(),
            10,
            durationSeconds);

        // Assert
        result.IsFailed.ShouldBeTrue();
        var error = result.Errors.OfType<ChallengeError>().Single();
        error.ShouldBe(ChallengeError.InvalidDurationSeconds);
    }

    [Fact]
    public void Creation_Should_ReturnFailure_When_TitleIsEmpty()
    {
        // Act
        var result = Challenge.Create(
            "",
            true,
            Guid.CreateVersion7(),
            10,
            300);

        // Assert
        result.IsFailed.ShouldBeTrue();
        var error = result.Errors.OfType<ChallengeError>().Single();
        error.ShouldBe(ChallengeError.InvalidTitle);
    }

    [Fact]
    public void Creation_Should_ReturnSuccess_When_ValidParameters()
    {
        // Act
        var result = Challenge.Create(
            "Valid Title",
            true,
            Guid.CreateVersion7(),
            30,
            300);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.FrameSecond.ShouldBe(30);
        result.Value.DurationSeconds.ShouldBe(300);
    }
}