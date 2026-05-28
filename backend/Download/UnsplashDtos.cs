using System.Text.Json.Serialization;

namespace Download;

// Wire shapes for the Unsplash search response. Internal: nothing outside this
// slice should know how Unsplash structures its JSON.

internal sealed record UnsplashSearchResponse(
    [property: JsonPropertyName("results")] IReadOnlyList<UnsplashPhoto> Results);

internal sealed record UnsplashPhoto(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("likes")] int Likes,
    [property: JsonPropertyName("urls")] UnsplashUrls Urls,
    [property: JsonPropertyName("links")] UnsplashLinks Links,
    [property: JsonPropertyName("user")] UnsplashUser? User);

internal sealed record UnsplashUrls(
    [property: JsonPropertyName("full")] string Full);

internal sealed record UnsplashLinks(
    [property: JsonPropertyName("download_location")] string? DownloadLocation);

internal sealed record UnsplashUser(
    [property: JsonPropertyName("name")] string? Name);
