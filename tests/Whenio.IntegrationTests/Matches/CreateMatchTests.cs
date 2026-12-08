using System.Net;
using System.Net.Http.Json;
using Shouldly;

namespace Whenio.IntegrationTests.Matches;

public sealed class CreateMatchTests(IntegrationTestWebAppFactory factory)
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
        
        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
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
        
        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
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
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}