using MockQueryable.NSubstitute;
using NSubstitute;
using SharedKernel.Application.Errors;
using Shouldly;
using Whenio.Application.Data;
using Whenio.Application.Matches.Queries;
using Whenio.Domain.Matches;

namespace Whenio.UnitTests.Matches;

public sealed class GetMatchQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_When_MatchDoesNotExist()
    {
        // Arrange
        var matches = new List<Match>().BuildMockDbSet();
        var dbContext = Substitute.For<IAppDbContext>();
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
        var match = Match.Create(Guid.NewGuid(), 100).Value;
        var matches = new List<Match> { match }.BuildMockDbSet();

        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Matches.Returns(matches);

        var handler = new GetMatchQueryHandler(dbContext);
        var query = new GetMatchQuery(match.Id);

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var matchResponse = result.Value;
        matchResponse.Id.ShouldBe(match.Id);
    }
}