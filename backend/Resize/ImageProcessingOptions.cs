namespace Resize;

public sealed class ImageProcessingOptions
{
    public const string SectionName = "ImageProcessing";

    public int SmallLongestEdge { get; set; } = 1024;
    public int ThumbnailLongestEdge { get; set; } = 256;
    public int JpegQuality { get; set; } = 90;
}
