using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using Shared;

namespace Download;

/// <summary>
/// Unsplash-backed implementation. Uses two named HTTP clients (configured by the
/// host): an authenticated one for the JSON API (rate-limited) and a plain one for
/// fetching image bytes from images.unsplash.com (not rate-limited).
/// </summary>
public sealed class UnsplashImageDownloadService : IImageDownloadService
{
    public const string ApiClientName = "unsplash-api";
    public const string ImagesClientName = "unsplash-images";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly UnsplashOptions _options;

    public UnsplashImageDownloadService(IHttpClientFactory httpClientFactory, IOptions<UnsplashOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<ImageCandidate>> SearchAsync(string query, CancellationToken ct)
    {
        var client = _httpClientFactory.CreateClient(ApiClientName);
        var requestUri = $"search/photos?query={Uri.EscapeDataString(query)}&per_page={_options.PerPage}&page=1";

        using var response = await client.GetAsync(requestUri, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException(
                $"Unsplash search failed ({(int)response.StatusCode} {response.ReasonPhrase}): {body}");
        }

        var payload = await response.Content.ReadFromJsonAsync<UnsplashSearchResponse>(ct);
        if (payload?.Results is null)
        {
            return [];
        }

        return payload.Results
            .Select(p => new ImageCandidate(
                Id: p.Id,
                FullUrl: p.Urls.Full,
                DownloadLocation: p.Links.DownloadLocation,
                Author: p.User?.Name ?? "Unknown",
                Likes: p.Likes))
            .ToList();
    }

    public async Task<byte[]> DownloadOriginalAsync(ImageCandidate candidate, CancellationToken cancellationToken)
    {
        await TriggerDownloadTrackingAsync(candidate, cancellationToken);

        var imagesClient = _httpClientFactory.CreateClient(ImagesClientName);
        using var response = await imagesClient.GetAsync(candidate.FullUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsByteArrayAsync(cancellationToken);
    }


    // Unsplash API guideline: trigger download tracking whenever an image is downloaded.
    // This is for their tracking, so failure must never block the actual download.
    // https://help.unsplash.com/en/articles/2511258-guideline-triggering-a-download
    private async Task TriggerDownloadTrackingAsync(ImageCandidate candidate, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(candidate.DownloadLocation))
        {
            return;
        }

        try
        {
            var client = _httpClientFactory.CreateClient(ApiClientName);
            using var response = await client.GetAsync(candidate.DownloadLocation, cancellationToken);
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            // Tracking is non-critical, ignore failures.
        }
    }
}
