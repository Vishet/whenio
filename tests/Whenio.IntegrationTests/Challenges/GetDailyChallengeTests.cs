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
        // Arrange
        var challenge = Challenge.Create(
            "Test Challenge",
            true,
            "test url",
            30);
        DbContext.Challenges.Add(challenge.Value);
        await DbContext.SaveChangesAsync();
        
        
        // Act
        var response = await HttpClient.GetAsync("/challenges/daily");

        // Assert
        response.StatusCode.ShouldBe(System.Net.HttpStatusCode.OK);
        var challengeResponse = await response.Content.ReadFromJsonAsync<ChallengeResponse>();
        challengeResponse.ShouldNotBeNull();
        challengeResponse.Id.ShouldBe(challenge.Value.Id);
    }
    
    [Fact]
    public async Task GetDailyChallenge_Should_Return_NotFound()
    {
        // Act
        var response = await HttpClient.GetAsync("/challenges/daily");

        // Assert
        response.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
    }
}