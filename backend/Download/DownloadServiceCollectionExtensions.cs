using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Download;

public static class DownloadServiceCollectionExtensions
{
    public static IServiceCollection AddDownloadModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<UnsplashOptions>(configuration.GetSection(UnsplashOptions.SectionName));

        services.AddHttpClient(UnsplashImageDownloadService.ApiClientName, (provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<UnsplashOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Client-ID", options.AccessKey);
        });

        services.AddHttpClient(UnsplashImageDownloadService.ImagesClientName);

        services.AddSingleton<IImageDownloadService, UnsplashImageDownloadService>();

        return services;
    }
}
