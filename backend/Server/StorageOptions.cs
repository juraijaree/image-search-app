namespace Server;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>Directory where processed images are written (absolute, or relative to the content root).</summary>
    public string Path { get; set; } = "images";

    /// <summary>Base URL the frontend uses to load images (the backend in dev, a CDN in production).</summary>
    public string PublicBaseUrl { get; set; } = "http://localhost:5264";

    /// <summary>URL path the images are served under.</summary>
    public string RequestPath { get; set; } = "/images";
}
