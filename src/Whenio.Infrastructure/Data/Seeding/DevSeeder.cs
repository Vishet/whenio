using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Whenio.Application.Storage;
using Whenio.Domain.Challenges;

namespace Whenio.Infrastructure.Data.Seeding;

public class DevSeeder(
    AppDbContext dbContext, 
    IBlobService blobService,
    ILogger<DevSeeder> logger)
{
    public async Task SeedAsync()
    {
        if (await dbContext.Challenges.AnyAsync())
        {
            logger.LogInformation("Ignoring dev seeing, database already has data.");
            return;
        }

        logger.LogInformation("Seeding database...");

        try
        {
            var assembly = typeof(DevSeeder).Assembly;
            const string resourceName = "Whenio.Infrastructure.Data.Seeding.Assets.SeedingFrame.jpg";

            await using var fileStream = assembly.GetManifestResourceStream(resourceName)
                                         ?? throw new FileNotFoundException(
                                             $"Embedded resource '{resourceName}' not found.");
            
            var fileId = await blobService.UploadAsync(fileStream, "image/jpeg");

            var challenge = Challenge.Create(
                "Daily Challenge",
                true,
                fileId,
                30,
                300).Value;

            dbContext.Challenges.Add(challenge);
            await dbContext.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }

        logger.LogInformation("Database seeding completed.");
    }
}