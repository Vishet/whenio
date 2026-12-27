using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Whenio.Application.Challenges.Queries;
using Whenio.Application.Matches.Queries;

namespace Whenio.IntegrationTests.Matches;

public sealed class GetMatchesTests(IntegrationTestWebAppFactory factory)
    : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Get_Should_ReturnOk()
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
        var createResponse = await HttpClient.PostAsJsonAsync("matches", request);
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<MatchResponse>();
        created.ShouldNotBeNull();

        // Act
        var response = await HttpClient.GetAsync("matches");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var matches = await response.Content.ReadFromJsonAsync<List<MatchResponse>>();
        matches.ShouldNotBeNull();

        var match = matches.Find(m => m.Id == created.Id);
        match.ShouldNotBeNull();
        match.PlayerId.ShouldBe(request.PlayerId);
        match.ChallengeId.ShouldBe(challenge.Id);
        match.GuessedSecond.ShouldBe(request.GuessedSecond);
        match.Score.ShouldBe(created.Score);
        match.TargetSecond.ShouldBe(30);
    }
}