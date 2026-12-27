using System.Net;
using System.Net.Http.Json;
using SharedKernel.Application;
using SharedKernel.Application.Errors;
using Shouldly;
using Whenio.Application.Challenges.Queries;
using Whenio.Application.Matches.Commands;
using Whenio.Application.Matches.Queries;
using Whenio.Domain.Challenges;
using Whenio.Domain.Matches;

namespace Whenio.IntegrationTests.Matches;

public sealed class RegisterMatchTests(IntegrationTestWebAppFactory factory)
    : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Creation_Should_ReturnBadRequest_When_MissingPlayerId()
    {
        // Arrange
        var request = new
        {
            ChallengeId = Guid.NewGuid(),
            GuessedSecond = 45
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("matches", request);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe((int)HttpStatusCode.BadRequest);
        var expectedError = new MissingFieldError<RegisterMatchCommand>(
            nameof(RegisterMatchCommand.PlayerId));
        problem.Detail.ShouldBe(expectedError.Message);
    }

    [Fact]
    public async Task Creation_Should_ReturnBadRequest_When_MissingChallengeId()
    {
        // Arrange
        var request = new
        {
            PlayerId = Guid.NewGuid(),
            GuessedSecond = 45
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("matches", request);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe((int)HttpStatusCode.BadRequest);
        var expectedError = new MissingFieldError<RegisterMatchCommand>(
            nameof(RegisterMatchCommand.ChallengeId));
        problem.Detail.ShouldBe(expectedError.Message);
    }

    [Fact]
    public async Task Creation_Should_ReturnNotFound_When_ChallengeDoesNotExist()
    {
        // Arrange
        var challengeId = Guid.NewGuid();
        var request = new
        {
            PlayerId = Guid.NewGuid(),
            ChallengeId = challengeId,
            GuessedSecond = 45
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("matches", request);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe((int)HttpStatusCode.NotFound);
        var expectedError = new NotFoundError<Challenge>(challengeId);
        problem.Detail.ShouldBe(expectedError.Message);
    }

    [Fact]
    public async Task Creation_Should_ReturnBadRequest_When_GuessedSecondExceedsDuration()
    {
        // Arrange
        var challenge = await HttpClient.GetFromJsonAsync<ChallengeResponse>("challenges/daily");
        challenge.ShouldNotBeNull();
        var request = new
        {
            PlayerId = Guid.NewGuid(),
            ChallengeId = challenge.Id,
            GuessedSecond = challenge.DurationSeconds + 1
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("matches", request);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe((int)HttpStatusCode.BadRequest);
        problem.Detail.ShouldBe(MatchError.InvalidGuessedSecond.Message);
    }

    [Fact]
    public async Task Creation_Should_ReturnCreatedWithScoreAndTargetSecond_When_Valid()
    {
        // Arrange
        var challenge = await HttpClient.GetFromJsonAsync<ChallengeResponse>("challenges/daily");
        challenge.ShouldNotBeNull();
        var request = new
        {
            PlayerId = Guid.NewGuid(),
            ChallengeId = challenge.Id,
            GuessedSecond = 45
        };

        // Act
        var response = await HttpClient.PostAsJsonAsync("matches", request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var createdResponse = await response.Content.ReadFromJsonAsync<MatchResponse>();
        createdResponse.ShouldNotBeNull();
        createdResponse.PlayerId.ShouldBe(request.PlayerId);
        createdResponse.ChallengeId.ShouldBe(challenge.Id);
        createdResponse.GuessedSecond.ShouldBe(45);
        createdResponse.Score.ShouldBe(80);
        createdResponse.TargetSecond.ShouldBe(30);

        var match = await DbContext.Matches.FindAsync(createdResponse.Id);
        match.ShouldNotBeNull();
        match.Score.ShouldBe(80);
    }

    [Fact]
    public async Task Creation_Should_ReturnConflict_When_PlayerAlreadyAttemptedChallenge()
    {
        // Arrange
        var challenge = await HttpClient.GetFromJsonAsync<ChallengeResponse>("challenges/daily");
        challenge.ShouldNotBeNull();
        var request = new
        {
            PlayerId = Guid.NewGuid(),
            ChallengeId = challenge.Id,
            GuessedSecond = 45
        };

        var firstResponse = await HttpClient.PostAsJsonAsync("matches", request);
        firstResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        // Act
        var secondResponse = await HttpClient.PostAsJsonAsync("matches", request);
        var problem = await secondResponse.Content.ReadFromJsonAsync<ApiProblemDetails>();

        // Assert
        secondResponse.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe((int)HttpStatusCode.Conflict);
        problem.Detail.ShouldBe(MatchError.DuplicateAttempt.Message);
    }
}