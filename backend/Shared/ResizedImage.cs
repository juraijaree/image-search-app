namespace Shared;

/// <summary>
/// The result of processing one image: public URLs for both rendered sizes
/// plus the metadata carried through from the original candidate.
/// </summary>
public sealed record ResizedImage(
    string Id,
    string ThumbnailUrl,
    string SmallUrl,
    string Author,
    int Likes);
