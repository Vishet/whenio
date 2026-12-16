using Shouldly;
using Whenio.Domain.Challenges;

namespace Whenio.UnitTests.Challenges;

public sealed class ChallengeTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(-120)]
    public void Creation_Should_ReturnFailure_When_InvalidFrameSecond(int frameSecond)
    {
        // Act
        var result = Challenge.Create(
            "Test Challenge", 
            true, 
            Guid.CreateVersion7(),
            frameSecond);

        // Assert
        result.IsFailed.ShouldBeTrue();
        var error = result.Errors.OfType<ChallengeError>().Single();
        error.ShouldBe(ChallengeError.InvalidFrameSecond);
    }
    
    [Fact]
    public void Creation_Should_ReturnFailure_When_TitleIsEmpty()
    {
        // Act
        var result = Challenge.Create(
            "", 
            true, 
            Guid.CreateVersion7(),
            10);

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
            30);

        // Assert
        result.IsSuccess.ShouldBeTrue();
    }
}