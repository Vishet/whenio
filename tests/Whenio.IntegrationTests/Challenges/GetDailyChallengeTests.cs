using System.Net.Http.Json;
using Shouldly;
using Whenio.Application.Challenges.Queries;
using Whenio.Domain.Challenges;

namespace Whenio.IntegrationTests.Challenges;

public sealed class GetDailyChallengeTests(IntegrationTestWebAppFactory factory)
    : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task GetDailyChallenge_Should_ReturnOk()
    {
        // Act
        var response = await HttpClient.GetAsync("/challenges/daily");

        // Assert
        response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
        var challengeResponse = await response.Content.ReadFromJsonAsync<ChallengeResponse>();
        challengeResponse.ShouldNotBeNull();
        challengeResponse.DurationSeconds.ShouldBeGreaterThan(0);
    }
}