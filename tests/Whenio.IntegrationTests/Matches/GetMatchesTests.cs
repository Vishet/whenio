using System.Net;
using System.Net.Http.Json;
using Shouldly;
using Whenio.Application.Matches.Queries;

namespace Whenio.IntegrationTests.Matches;

public sealed class GetMatchesTests(IntegrationTestWebAppFactory factory)
    : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Get_Should_ReturnOk()
    {
        // Arrange
        var request = new
        {
            PlayerId = Guid.NewGuid(),
            Score = 8
        };
        var createResponse = await HttpClient.PostAsJsonAsync("matches", request);
        createResponse.EnsureSuccessStatusCode();
        var matchId = await createResponse.Content.ReadFromJsonAsync<Guid>();
            
        // Act
        var response = await HttpClient.GetAsync("matches");
        
        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var matches = await response.Content.ReadFromJsonAsync<List<MatchResponse>>();
        matches.ShouldNotBeNull();
        
        var createdMatch = matches.Find(m => m.Id == matchId);
        createdMatch.ShouldNotBeNull();
        createdMatch.PlayerId.ShouldBe(request.PlayerId);
        createdMatch.Score.ShouldBe(request.Score);
    }
}