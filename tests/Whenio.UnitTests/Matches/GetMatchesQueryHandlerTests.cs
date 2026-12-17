using MockQueryable.NSubstitute;
using NSubstitute;
using Shouldly;
using Whenio.Application.Data;
using Whenio.Application.Matches.Queries;
using Whenio.Domain.Matches;

namespace Whenio.UnitTests.Matches;

public sealed class GetMatchesQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnListOfMatchResponses_When_MatchesExist()
    {
        // Arrange
        var matches = new List<Match>
        {
            Match.Create(Guid.NewGuid(), 100).Value,
            Match.Create(Guid.NewGuid(), 54).Value
        }.BuildMockDbSet();

        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Matches.Returns(matches);

        var handler = new GetMatchesQueryHandler(dbContext);
        var query = new GetMatchesQuery();

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var matchResponses = result.Value;
        matchResponses.Count.ShouldBe(2);
        matchResponses[0].Id.ShouldBe(matches.ElementAt(0).Id);
        matchResponses[1].Id.ShouldBe(matches.ElementAt(1).Id);
        
    }
    
    [Fact]
    public async Task Handle_Should_ReturnEmptyList_When_NoMatchesExist()
    {
        // Arrange
        var matches = new List<Match>().BuildMockDbSet();

        var dbContext = Substitute.For<IAppDbContext>();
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