using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Whenio.Application.Data;
using Whenio.Application.Matches.Queries;
using Whenio.Domain.Challenges;
using Whenio.Domain.Matches;

namespace Whenio.UnitTests.Matches;

public sealed class GetMatchesQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnListOfMatchResponses_When_MatchesExist()
    {
        // Arrange
        var challenge = Challenge.Create("Daily", true, Guid.NewGuid(), 30, 300).Value;
        var matchList = new List<Match>
        {
            Match.Create(Guid.NewGuid(), challenge, 30).Value,
            Match.Create(Guid.NewGuid(), challenge, 45).Value
        };
        var challenges = new List<Challenge> { challenge }.BuildMockDbSet();
        var matches = matchList.BuildMockDbSet();

        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        dbContext.Matches.Returns(matches);

        var handler = new GetMatchesQueryHandler(dbContext);
        var query = new GetMatchesQuery();

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var matchResponses = result.Value;
        matchResponses.Count.ShouldBe(2);
        matchResponses[0].Id.ShouldBe(matchList[0].Id);
        matchResponses[0].TargetSecond.ShouldBe(challenge.FrameSecond);
        matchResponses[1].Id.ShouldBe(matchList[1].Id);
        matchResponses[1].TargetSecond.ShouldBe(challenge.FrameSecond);
    }

    [Fact]
    public async Task Handle_Should_ReturnEmptyList_When_NoMatchesExist()
    {
        // Arrange
        var challenges = new List<Challenge>().BuildMockDbSet();
        var matches = new List<Match>().BuildMockDbSet();
        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        dbContext.Matches.Returns(matches);

        var handler = new GetMatchesQueryHandler(dbContext);
        var query = new GetMatchesQuery();

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var matchResponses = result.Value;
        matchResponses.Count.ShouldBe(0);
    }
}