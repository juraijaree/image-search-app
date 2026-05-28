using Microsoft.Extensions.Options;
using Shared;
using SkiaSharp;

namespace Resize;

/// <summary>
/// SkiaSharp implementation. Decodes the original once, then renders a small and a
/// thumbnail version scaled so the longest edge matches the configured size,
/// preserving aspect ratio and never upscaling.
/// </summary>
public sealed class SkiaSharpImageResizeService : IImageResizeService
{
    private static readonly SKSamplingOptions Sampling = new(SKCubicResampler.Mitchell);

    private readonly IImageStorageService _storage;
    private readonly ImageProcessingOptions _options;

    public SkiaSharpImageResizeService(IImageStorageService storage, IOptions<ImageProcessingOptions> options)
    {
        _storage = storage;
        _options = options.Value;
    }

    public async Task<ResizedImage> ResizeAsync(
        ImageCandidate candidate, byte[] originalBytes, CancellationToken cancellationToken)
    {
        using var original = SKBitmap.Decode(originalBytes)
            ?? throw new InvalidOperationException("Image could not be decoded.");

        var smallUrl = await RenderAndSaveAsync(
            original, _options.SmallLongestEdge, $"{candidate.Id}-small.jpg", cancellationToken);
        var thumbnailUrl = await RenderAndSaveAsync(
            original, _options.ThumbnailLongestEdge, $"{candidate.Id}-thumb.jpg", cancellationToken);

        return new ResizedImage(
            Id: candidate.Id,
            ThumbnailUrl: thumbnailUrl,
            SmallUrl: smallUrl,
            Author: candidate.Author,
            Likes: candidate.Likes);
    }

    private async Task<string> RenderAndSaveAsync(
        SKBitmap source, int longestEdge, string fileName, CancellationToken cancellationToken)
    {
        var (width, height) = ScaledDimensions(source.Width, source.Height, longestEdge);

        using var resized = source.Resize(new SKImageInfo(width, height), Sampling)
            ?? throw new InvalidOperationException("Image could not be resized.");
        using var image = SKImage.FromBitmap(resized);
        using var encoded = image.Encode(SKEncodedImageFormat.Jpeg, _options.JpegQuality);

        return await _storage.SaveAsync(fileName, encoded.ToArray(), cancellationToken);
    }

    // Scale so the longest edge == target, preserving aspect ratio. Never upscales.
    private static (int Width, int Height) ScaledDimensions(int width, int height, int longestEdge)
    {
        var scale = Math.Min(1.0, (double)longestEdge / Math.Max(width, height));
        return (
            Math.Max(1, (int)Math.Round(width * scale)),
            Math.Max(1, (int)Math.Round(height * scale)));
    }
}
