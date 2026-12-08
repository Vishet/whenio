using NSubstitute;
using Shouldly;
using Whenio.Application.Data;
using Whenio.Application.Matches.Commands;
using Whenio.Domain.Matches;

namespace Whenio.UnitTests.Matches;

public sealed class RegisterMatchCommandHandlerTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(113)]
    public async Task Handle_Should_ReturnFailure_When_InvalidScore(int invalidScore)
    {
        // Arrange
        var dbContext = Substitute.For<IAppDbContext>();
        var handler = new RegisterMatchCommandHandler(dbContext);
        var playerId = Guid.NewGuid();
        var command = new RegisterMatchCommand(playerId, invalidScore);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        result.IsFailed.ShouldBeTrue();
        var error = result.Errors.OfType<MatchError>().Single();
        error.ShouldBe(MatchError.InvalidScore);
        dbContext.Matches.DidNotReceive().Add(Arg.Is<Match>(m =>
            m.PlayerId == playerId &&
            m.Score == invalidScore));
        await dbContext.DidNotReceive().SaveChangesAsync();
    }
    
    [Fact]
    public async Task Handle_Should_ReturnSuccess_When_ValidScore()
    {
        // Arrange
        var dbContext = Substitute.For<IAppDbContext>();
        var handler = new RegisterMatchCommandHandler(dbContext);
        var playerId = Guid.NewGuid();
        const int validScore = 50;
        var command = new RegisterMatchCommand(playerId, validScore);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        dbContext.Matches.Received(1).Add(Arg.Is<Match>(m =>
            m.PlayerId == playerId &&
            m.Score == validScore));
        await dbContext.Received(1).SaveChangesAsync();
    }
}