using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Whenio.Application.Data;
using Whenio.Application.Storage;
using Whenio.Infrastructure.Data;
using Whenio.Infrastructure.Data.Seeding;
using Whenio.Infrastructure.Storage;

namespace Whenio.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var databaseConnectionString = configuration.GetConnectionString("Database");
        if (string.IsNullOrWhiteSpace(databaseConnectionString))
        {
            throw new InvalidOperationException(
                "Database connection string is not configured.");
        }

        services.AddDbContext<AppDbContext>(options =>
            options
                .UseNpgsql(databaseConnectionString)
                .UseSnakeCaseNamingConvention());
        
        services.AddScoped<IAppDbContext, AppDbContext>();
        
        services.Configure<StorageOptions>(
            configuration.GetSection(StorageOptions.SectionName));

        services.AddSingleton<IBlobService, BlobService>();
        var blobConnectionString = configuration.GetConnectionString("BlobStorage");
        if (string.IsNullOrWhiteSpace(blobConnectionString))
        {
            throw new InvalidOperationException(
                "Blob storage connection string is not configured.");
        }

        services.AddSingleton(_ => new BlobServiceClient(blobConnectionString));

        services.AddScoped<DevSeeder>();
        
        return services;
    }
}