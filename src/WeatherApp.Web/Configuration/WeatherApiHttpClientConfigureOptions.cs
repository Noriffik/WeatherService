using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;
using WeatherApp.Application.Interfaces;
using WeatherApp.Application.Options;

namespace WeatherApp.Web.Configuration;

public sealed class WeatherApiHttpClientConfigureOptions(IOptions<WeatherApiOptions> options)
    : IConfigureNamedOptions<HttpClientFactoryOptions>
{
    public void Configure(string? name, HttpClientFactoryOptions factoryOptions)
    {
        if (name != typeof(IWeatherApiService).FullName)
            return;

        var opts = options.Value;

        factoryOptions.HttpClientActions.Add(client =>
        {
            client.BaseAddress = new Uri(opts.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherApp/1.0 (.NET 10)");
        });
    }

    public void Configure(HttpClientFactoryOptions options) => Configure(null, options);
}