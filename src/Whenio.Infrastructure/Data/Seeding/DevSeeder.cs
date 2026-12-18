using Azure.Storage.Blobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Whenio.Domain.Challenges;

namespace Whenio.Infrastructure.Data.Seeding;

public class DevSeeder(
    AppDbContext dbContext, 
    BlobServiceClient blobServiceClient,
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
            var container = blobServiceClient.GetBlobContainerClient("frames");
            await container.CreateIfNotExistsAsync();

            var fileId = Guid.Parse("f47ac10b-58cc-4372-a567-0e02b2c3d479");
            var blobClient = container.GetBlobClient(fileId.ToString());
            
            var filePath = "src/Whenio.Infrastructure/Data/Seeding/Assets" + fileId + ".png";
            await blobClient.UploadAsync(filePath, overwrite: true);

            var challenge = Challenge.Create(
                "Daily Challenge",
                true,
                fileId,
                30).Value;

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