using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.Azurite;
using Testcontainers.PostgreSql;
using Whenio.Infrastructure.Data;

namespace Whenio.IntegrationTests;

public sealed class IntegrationTestWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:18")
        .WithDatabase("whenio-tests")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();
    
    private readonly AzuriteContainer _blobContainer = new AzuriteBuilder(
            "mcr.microsoft.com/azure-storage/azurite:3.33.0")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Database", _dbContainer.GetConnectionString());
        builder.UseSetting("ConnectionStrings:BlobStorage", _blobContainer.GetConnectionString());
    }
    
    public async Task InitializeAsync()
    {
        await _blobContainer.StartAsync();
        await _dbContainer.StartAsync();
        
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        await _blobContainer.DisposeAsync();
        await _dbContainer.DisposeAsync();
        await base.DisposeAsync();
    }
}