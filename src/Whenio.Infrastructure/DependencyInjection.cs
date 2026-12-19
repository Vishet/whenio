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
        services.AddDbContext<AppDbContext>(options =>
            options
                .UseNpgsql(configuration.GetConnectionString("Database"))
                .UseSnakeCaseNamingConvention());
        
        services.AddScoped<IAppDbContext, AppDbContext>();
        
        services.Configure<StorageOptions>(
            configuration.GetSection(StorageOptions.SectionName));

        services.AddSingleton<IBlobService, BlobService>();
        services.AddSingleton(_ => new BlobServiceClient(
            configuration.GetConnectionString("BlobStorage") 
            ?? throw new InvalidOperationException(
                "Blob storage connection string is not configured.")));

        services.AddScoped<DevSeeder>();
        
        return services;
    }
}