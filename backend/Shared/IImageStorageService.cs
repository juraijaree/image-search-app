namespace Shared;

/// <summary>
/// Abstracts where processed images live. Today this writes to local disk and
/// returns a URL served by the backend; in production the same interface would
/// push to S3 and return a CloudFront URL. Callers only ever see a URL.
/// </summary>
public interface IImageStorageService
{
    Task<string> SaveAsync(string fileName, byte[] content, CancellationToken cancellationToken);
}
