using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Resize;

public static class ResizeServiceCollectionExtensions
{
    public static IServiceCollection AddResizeModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ImageProcessingOptions>(configuration.GetSection(ImageProcessingOptions.SectionName));
        services.AddSingleton<IImageResizeService, SkiaSharpImageResizeService>();

        return services;
    }
}
