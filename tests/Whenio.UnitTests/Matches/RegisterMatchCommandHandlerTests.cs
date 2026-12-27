using MockQueryable.NSubstitute;
using NSubstitute;
using SharedKernel.Application.Errors;
using Shouldly;
using Whenio.Application.Data;
using Whenio.Application.Matches.Commands;
using Whenio.Domain.Challenges;
using Whenio.Domain.Matches;

namespace Whenio.UnitTests.Matches;

public sealed class RegisterMatchCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_When_ChallengeDoesNotExist()
    {
        // Arrange
        var challenges = new List<Challenge>().BuildMockDbSet();
        var matches = new List<Match>().BuildMockDbSet();
        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        dbContext.Matches.Returns(matches);
        var handler = new RegisterMatchCommandHandler(dbContext);
        var command = new RegisterMatchCommand(Guid.NewGuid(), Guid.NewGuid(), 45);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        result.IsFailed.ShouldBeTrue();
        result.Errors.ShouldContain(e => e is NotFoundError<Challenge>);
        dbContext.Matches.DidNotReceive().Add(Arg.Any<Match>());
        await dbContext.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task Handle_Should_ReturnConflict_When_PlayerAlreadyAttemptedChallenge()
    {
        // Arrange
        var playerId = Guid.NewGuid();
        var challenge = Challenge.Create("Daily", true, Guid.NewGuid(), 30, 300).Value;
        var existingMatch = Match.Create(playerId, challenge, 40).Value;
        var challenges = new List<Challenge> { challenge }.BuildMockDbSet();
        var matches = new List<Match> { existingMatch }.BuildMockDbSet();

        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        dbContext.Matches.Returns(matches);
        var handler = new RegisterMatchCommandHandler(dbContext);
        var command = new RegisterMatchCommand(playerId, challenge.Id, 45);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        result.IsFailed.ShouldBeTrue();
        var error = result.Errors.OfType<MatchError>().Single();
        error.ShouldBe(MatchError.DuplicateAttempt);
        dbContext.Matches.DidNotReceive().Add(Arg.Any<Match>());
        await dbContext.DidNotReceive().SaveChangesAsync();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(301)]
    public async Task Handle_Should_ReturnFailure_When_InvalidGuessedSecond(int invalidGuessedSecond)
    {
        // Arrange
        var challenge = Challenge.Create("Daily", true, Guid.NewGuid(), 30, 300).Value;
        var challenges = new List<Challenge> { challenge }.BuildMockDbSet();
        var matches = new List<Match>().BuildMockDbSet();
        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        dbContext.Matches.Returns(matches);
        var handler = new RegisterMatchCommandHandler(dbContext);
        var playerId = Guid.NewGuid();
        var command = new RegisterMatchCommand(playerId, challenge.Id, invalidGuessedSecond);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        result.IsFailed.ShouldBeTrue();
        var error = result.Errors.OfType<MatchError>().Single();
        error.ShouldBe(MatchError.InvalidGuessedSecond);
        dbContext.Matches.DidNotReceive().Add(Arg.Any<Match>());
        await dbContext.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task Handle_Should_ReturnMatchResponse_When_ValidRequest()
    {
        // Arrange
        var challenge = Challenge.Create("Daily", true, Guid.NewGuid(), 30, 300).Value;
        var challenges = new List<Challenge> { challenge }.BuildMockDbSet();
        var matches = new List<Match>().BuildMockDbSet();
        var dbContext = Substitute.For<IAppDbContext>();
        dbContext.Challenges.Returns(challenges);
        dbContext.Matches.Returns(matches);
        var handler = new RegisterMatchCommandHandler(dbContext);
        var playerId = Guid.NewGuid();
        const int guessedSecond = 45;
        var command = new RegisterMatchCommand(playerId, challenge.Id, guessedSecond);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var response = result.Value;
        response.PlayerId.ShouldBe(playerId);
        response.ChallengeId.ShouldBe(challenge.Id);
        response.GuessedSecond.ShouldBe(guessedSecond);
        response.Score.ShouldBe(80);
        response.TargetSecond.ShouldBe(30);
        dbContext.Matches.Received(1).Add(Arg.Is<Match>(m =>
            m.PlayerId == playerId &&
            m.ChallengeId == challenge.Id &&
            m.GuessedSecond == guessedSecond &&
            m.Score == 80));
        await dbContext.Received(1).SaveChangesAsync();
    }
}