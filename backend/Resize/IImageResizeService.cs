using Shared;

namespace Resize;

public interface IImageResizeService
{
    Task<ResizedImage> ResizeAsync(ImageCandidate candidate, byte[] originalBytes, CancellationToken cancellationToken);
}
