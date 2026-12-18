using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.Extensions.Configuration;
using Whenio.Application.Storage;

namespace Whenio.Infrastructure.Storage;

public sealed class BlobService(
    BlobServiceClient blobServiceClient,
    IConfiguration configuration) : IBlobService
{
    private readonly string _containerName = configuration
        .GetSection("AzureStorage:ContainerName")
        .Value ?? throw new InvalidOperationException("Container name is not configured.");
    
    public async Task<Guid> UploadAsync(
        Stream stream, string contentType, CancellationToken cancellationToken = default)
    {
        var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
        await containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
        
        var fileId = Guid.CreateVersion7();
        var blobClient = containerClient.GetBlobClient(fileId.ToString());
        
        await blobClient.UploadAsync(
            stream, 
            new BlobHttpHeaders { ContentType = contentType }, 
            cancellationToken: cancellationToken);

        return fileId;
    }

    public async Task<FileResponse> DownloadAsync(
        Guid fileId, CancellationToken cancellationToken = default)
    {
        var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);

        var blobClient = containerClient.GetBlobClient(fileId.ToString());
        
        var response = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);

        return new FileResponse(response.Value.Content, response.Value.Details.ContentType);
    }

    public async Task DeleteAsync(Guid fileId, CancellationToken cancellationToken = default)
    {
        var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);

        var blobClient = containerClient.GetBlobClient(fileId.ToString());
        
        await blobClient.DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }
    
    public string GetUrl(Guid fileId)
    {
        var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);
        var blobClient = containerClient.GetBlobClient(fileId.ToString());
        
        if(!blobClient.CanGenerateSasUri)
        {
            throw new InvalidOperationException("Cannot generate SAS URI for the blob.");
        }

        var minutes = int.TryParse(configuration
            .GetSection("AzureStorage:SasExpirationMinutes").Value, out var result) 
                ? result : 15;
        
        var sasUri = blobClient.GenerateSasUri(
            BlobSasPermissions.Read, DateTimeOffset.UtcNow.AddMinutes(minutes));
        
        return sasUri.ToString();
    }
}