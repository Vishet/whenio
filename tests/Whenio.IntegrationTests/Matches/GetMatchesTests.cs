using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SharedKernel.Application.DTOs;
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
        var created = await createResponse.Content.ReadFromJsonAsync<CreateCommandResponse>();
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
        match.Score.ShouldBe(request.Score);
    }
}