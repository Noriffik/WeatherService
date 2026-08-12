using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using WeatherApp.Application.Options;

namespace WeatherApp.Web.Configuration;

public sealed class MemoryCacheConfigureOptions(
    IOptions<AppMemoryCacheOptions> appOptions) 
    : IConfigureOptions<MemoryCacheOptions>
{
    public void Configure(MemoryCacheOptions options)
    {
        var opts = appOptions.Value;
        options.SizeLimit = opts.SizeLimitBytes;
        options.CompactionPercentage = (float)opts.CompactionPercentage;
    }
}