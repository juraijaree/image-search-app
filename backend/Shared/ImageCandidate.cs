namespace Shared;

/// <summary>
/// A single Unsplash search hit, carrying everything the pipeline needs to
/// download and attribute the image. Produced by the Download slice.
/// </summary>
public sealed record ImageCandidate(
    string Id,
    string FullUrl,
    string? DownloadLocation,
    string Author,
    int Likes);
