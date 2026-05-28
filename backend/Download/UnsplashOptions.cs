namespace Download;

public sealed class UnsplashOptions
{
    public const string SectionName = "Unsplash";

    public string AccessKey { get; set; } = "";
    public string BaseUrl { get; set; } = "https://api.unsplash.com";
    public int PerPage { get; set; } = 25;
}
