namespace Whenio.Application.Storage;

public interface IBlobService
{
    Task<Guid> UploadAsync(
        Stream stream, string contentType, CancellationToken cancellationToken = default);
    
    Task<FileResponse> DownloadAsync(Guid fileId, CancellationToken cancellationToken = default);
    
    Task DeleteAsync(Guid fileId, CancellationToken cancellationToken = default);

    string GetUrl(Guid fileId);
}

public record FileResponse(Stream Stream, string ContentType);