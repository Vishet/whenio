using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Whenio.Application.Storage;

namespace Whenio.Infrastructure.Storage;

public sealed class BlobService(
    BlobServiceClient blobServiceClient,
    IOptions<StorageOptions> storageOptions) : IBlobService
{
    private readonly StorageOptions _storageOptions = storageOptions.Value;
    
    public async Task<Guid> UploadAsync(
        Stream stream, string contentType, CancellationToken cancellationToken = default)
    {
        var container = blobServiceClient.GetBlobContainerClient(_storageOptions.ContainerName);
        await container.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
        
        var fileId = Guid.CreateVersion7();
        var blobClient = container.GetBlobClient(fileId.ToString());
        
        await blobClient.UploadAsync(
            stream, 
            new BlobHttpHeaders { ContentType = contentType }, 
            cancellationToken: cancellationToken);

        return fileId;
    }

    public async Task<FileResponse> DownloadAsync(
        Guid fileId, CancellationToken cancellationToken = default)
    {
        var container = blobServiceClient.GetBlobContainerClient(_storageOptions.ContainerName);

        var blobClient = container.GetBlobClient(fileId.ToString());
        
        var response = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);

        return new FileResponse(response.Value.Content, response.Value.Details.ContentType);
    }

    public async Task DeleteAsync(Guid fileId, CancellationToken cancellationToken = default)
    {
        var container = blobServiceClient.GetBlobContainerClient(_storageOptions.ContainerName);

        var blobClient = container.GetBlobClient(fileId.ToString());
        
        await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }
    
    public string GetUrl(Guid fileId)
    {
        var container = blobServiceClient.GetBlobContainerClient(_storageOptions.ContainerName);
        var blobClient = container.GetBlobClient(fileId.ToString());
        
        if(!blobClient.CanGenerateSasUri)
        {
            throw new InvalidOperationException("Cannot generate SAS URI for the blob.");
        }

        var sasUri = blobClient.GenerateSasUri(
            BlobSasPermissions.Read, 
            DateTimeOffset.UtcNow.AddMinutes(_storageOptions.SasExpirationMinutes));
        
        return sasUri.ToString();
    }
}