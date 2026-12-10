using System.Net;
using System.Net.Http.Json;
using SharedKernel.Application;
using SharedKernel.Application.DTOs;
using SharedKernel.Application.Errors;
using Shouldly;
using Whenio.Application.Matches.Queries;
using Whenio.Domain.Matches;

namespace Whenio.IntegrationTests.Matches;

public sealed class GetMatchTests(IntegrationTestWebAppFactory factory) 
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
        var createdMatch = await createResponse.Content.ReadFromJsonAsync<CreateCommandResponse>();
        createdMatch.ShouldNotBeNull();    
        
        // Act
        var response = await HttpClient.GetAsync($"matches/{createdMatch.Id}");
        
        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        
        var match = await response.Content.ReadFromJsonAsync<MatchResponse>();
        match.ShouldNotBeNull();
        
        match.Id.ShouldBe(createdMatch.Id);
        match.PlayerId.ShouldBe(request.PlayerId);
        match.Score.ShouldBe(request.Score);
    }
    
    [Fact]
    public async Task Get_Should_ReturnNotFound_When_MatchDoesNotExist()
    {
        // Arrange
        var nonExistentMatchId = Guid.NewGuid();
        
        // Act
        var response = await HttpClient.GetAsync($"matches/{nonExistentMatchId}");
        
        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe((int)HttpStatusCode.NotFound);
        var expectedError = new NotFoundError<Match>(nonExistentMatchId);
        problem.Detail.ShouldBe(expectedError.Message);
    }
}