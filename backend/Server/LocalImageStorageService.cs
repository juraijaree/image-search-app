using Microsoft.Extensions.Options;
using Shared;

namespace Server;

/// <summary>
/// Writes processed images to a local directory and returns a backend-served URL.
/// The production swap would be an S3-backed implementation returning a CDN URL —
/// callers (the Resize slice) never change.
/// </summary>
public sealed class LocalImageStorageService : IImageStorageService
{
    private readonly StorageOptions _options;

    public LocalImageStorageService(IOptions<StorageOptions> options, IHostEnvironment environment)
    {
        _options = options.Value;
        RootPath = Path.IsPathRooted(_options.Path)
            ? _options.Path
            : Path.Combine(environment.ContentRootPath, _options.Path);
        Directory.CreateDirectory(RootPath);
    }

    /// <summary>Physical directory images are written to; used to wire static file serving.</summary>
    public string RootPath { get; }

    public async Task<string> SaveAsync(string fileName, byte[] content, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(RootPath, fileName);
        await File.WriteAllBytesAsync(fullPath, content, cancellationToken);

        var baseUrl = _options.PublicBaseUrl.TrimEnd('/');
        var requestPath = _options.RequestPath.Trim('/');
        return $"{baseUrl}/{requestPath}/{fileName}";
    }
}
