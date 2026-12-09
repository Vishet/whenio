namespace Whenio.IntegrationTests;

[Collection(nameof(IntegrationTestCollection))]
public abstract class BaseIntegrationTest(IntegrationTestWebAppFactory factory)
{
    public record ApiProblemDetails(
        string? Type,
        string? Title,
        int? Status,
        string? Detail,
        IReadOnlyList<ApiErrorDetail>? Errors,
        string? TraceId
    );

    public record ApiErrorDetail(
        string Message,
        string Code,
        string Type
    );
    
    protected HttpClient HttpClient { get; } = factory.CreateClient();
}