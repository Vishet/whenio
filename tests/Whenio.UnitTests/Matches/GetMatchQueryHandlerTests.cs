using MockQueryable.NSubstitute;
using NSubstitute;
using SharedKernel.Application.Errors;
using Shouldly;
using Whenio.Application.Data;
using Whenio.Application.Matches.Queries;
using Whenio.Domain.Challenges;
using Whenio.Domain.Matches;

namespace Whenio.UnitTests.Matches;

public sealed class GetMatchQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_When_MatchDoesNotExist()
    {
        // Arrange
        var challenges = new List<Challenge>().BuildMockDbSet();
        var matches = new List<Match>().BuildMockDbSet();
        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        dbContext.Matches.Returns(matches);

        var handler = new GetMatchQueryHandler(dbContext);
        var query = new GetMatchQuery(Guid.NewGuid());

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.IsFailed.ShouldBeTrue();
        result.Errors.ShouldContain(e => e is NotFoundError<Match>);
    }

    [Fact]
    public async Task Handle_Should_ReturnMatchResponse_When_MatchExists()
    {
        // Arrange
        var challenge = Challenge.Create("Daily", true, Guid.NewGuid(), 30, 300).Value;
        var match = Match.Create(Guid.NewGuid(), challenge, 45).Value;
        var challenges = new List<Challenge> { challenge }.BuildMockDbSet();
        var matches = new List<Match> { match }.BuildMockDbSet();

        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        dbContext.Matches.Returns(matches);

        var handler = new GetMatchQueryHandler(dbContext);
        var query = new GetMatchQuery(match.Id);

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var matchResponse = result.Value;
        matchResponse.Id.ShouldBe(match.Id);
        matchResponse.PlayerId.ShouldBe(match.PlayerId);
        matchResponse.ChallengeId.ShouldBe(challenge.Id);
        matchResponse.GuessedSecond.ShouldBe(match.GuessedSecond);
        matchResponse.Score.ShouldBe(match.Score);
        matchResponse.TargetSecond.ShouldBe(challenge.FrameSecond);
    }
}