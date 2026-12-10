using System.Net;
using System.Net.Http.Json;
using SharedKernel.Application;
using SharedKernel.Application.DTOs;
using SharedKernel.Application.Errors;
using Shouldly;
using Whenio.Application.Matches.Commands;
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
            Score = 100
        };
        
        // Act
        var response = await HttpClient.PostAsJsonAsync("matches", request);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        
        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe((int)HttpStatusCode.BadRequest);
        var expectedError = MissingFieldError.Create(
            nameof(RegisterMatchCommand), nameof(RegisterMatchCommand.PlayerId));
        problem.Detail.ShouldBe(expectedError.Message);
    }
    
    [Fact]
    public async Task Creation_Should_ReturnBadRequest_When_Invalid()
    {
        // Arrange
        var request = new
        {
            PlayerId = Guid.NewGuid(),
            Score = 122
        };
        
        // Act
        var response = await HttpClient.PostAsJsonAsync("matches", request);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        
        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problem.ShouldNotBeNull();
        problem.Status.ShouldBe((int)HttpStatusCode.BadRequest);
        problem.Detail.ShouldBe(MatchError.InvalidScore.Message);
    }

    [Fact]
    public async Task Creation_Should_ReturnOk_When_Valid()
    {
        // Arrange
        var request = new
        {
            PlayerId = Guid.NewGuid(),
            Score = 88
        };
        
        // Act
        var response = await HttpClient.PostAsJsonAsync("matches", request);
        
        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var createdResponse = await response.Content.ReadFromJsonAsync<CreateCommandResponse>();
        createdResponse.ShouldNotBeNull();
        var match = await DbContext.Matches.FindAsync(createdResponse.Id);
        match.ShouldNotBeNull();
    }
}