using Shared;

namespace Download;

/// <summary>
/// Slice 2. Talks to Unsplash: searches for candidates and fetches the original
/// bytes for a chosen image. Knows nothing about resizing or jobs.
/// </summary>
public interface IImageDownloadService
{
    Task<IReadOnlyList<ImageCandidate>> SearchAsync(string query, CancellationToken cancellationToken);

    Task<byte[]> DownloadOriginalAsync(ImageCandidate candidate, CancellationToken cancellationToken);
}
