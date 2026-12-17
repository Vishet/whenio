using Microsoft.Extensions.DependencyInjection;
using Whenio.Application.Storage;
using Whenio.Infrastructure.Data;
using Whenio.Infrastructure.Storage;

namespace Whenio.IntegrationTests;

[Collection(nameof(IntegrationTestCollection))]
public abstract class BaseIntegrationTest : IDisposable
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

    protected readonly HttpClient HttpClient;
    protected readonly AppDbContext DbContext;
    protected readonly IBlobService BlobService;
    private readonly IServiceScope _scope;
    
    protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
    {
        HttpClient = factory.CreateClient();
 
         _scope = factory.Services.CreateScope();
        DbContext = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
        BlobService = _scope.ServiceProvider.GetRequiredService<IBlobService>();
    }
    
    protected T GetService<T>() where T : class
    {
        return _scope.ServiceProvider.GetRequiredService<T>();
    }
    
    public void Dispose()
    {
        HttpClient.Dispose();
        _scope.Dispose();
        GC.SuppressFinalize(this);
    }
}