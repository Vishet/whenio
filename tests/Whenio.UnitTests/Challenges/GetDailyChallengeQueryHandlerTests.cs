using MockQueryable.NSubstitute;
using NSubstitute;
using SharedKernel.Application.Errors;
using Shouldly;
using Whenio.Application.Challenges.Queries;
using Whenio.Application.Data;
using Whenio.Application.Storage;
using Whenio.Domain.Challenges;

namespace Whenio.UnitTests.Challenges;

public sealed class GetDailyChallengeQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_When_NoDailyChallengeExists()
    {
        // Arrange
        var challenges = new List<Challenge>().BuildMockDbSet();
        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        
        var blobService = Substitute.For<IBlobService>();
        var handler = new GetDailyChallengeQueryHandler(dbContext, blobService);
        var query = new GetDailyChallengeQuery();

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.IsFailed.ShouldBeTrue();
        result.Errors.ShouldContain(e => e is NotFoundError<Challenge>);
    }
 
    [Fact]
    public async Task Handle_Should_ReturnChallengeResponse_When_DailyChallengeExists()
    {
        // Arrange
        var challenge = Challenge.Create(
            "Daily Challenge",
            true,
            Guid.NewGuid(),
            30,
            300).Value;
        var challenges = new List<Challenge> { challenge }.BuildMockDbSet();
        
        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        
        var blobService = Substitute.For<IBlobService>();
        blobService.GetUrl(challenge.FrameId).Returns("https://example.com/frame.jpg");
        
        var handler = new GetDailyChallengeQueryHandler(dbContext, blobService);
        var query = new GetDailyChallengeQuery();

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var response = result.Value;
        response.Id.ShouldBe(challenge.Id);
        response.Title.ShouldBe(challenge.Title);
        response.Daily.ShouldBe(challenge.Daily);
        response.FrameUrl.ShouldBe("https://example.com/frame.jpg");
        response.DurationSeconds.ShouldBe(challenge.DurationSeconds);
    }
}