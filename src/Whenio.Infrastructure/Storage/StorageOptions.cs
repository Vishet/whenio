namespace Whenio.Infrastructure.Storage;

public class StorageOptions
{
    public const string SectionName = "AzureStorage";
    
    public required string ContainerName { get; set; }
    public int SasExpirationMinutes { get; set; } = 15;
}