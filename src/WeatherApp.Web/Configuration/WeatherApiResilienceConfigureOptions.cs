using Microsoft.Extensions.Http;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Timeout;
using WeatherApp.Application.Interfaces;
using WeatherApp.Application.Options;
using WeatherApp.Infrastructure.Services;

namespace WeatherApp.Web.Configuration;

public static class WeatherApiServiceCollectionExtensions
{
    public static IServiceCollection AddWeatherApiClient(this IServiceCollection services)
    {
        var optionsProvider = services.BuildServiceProvider();
        var weatherApiOptions = optionsProvider.GetRequiredService<IOptions<WeatherApiOptions>>().Value;
        var resilience = weatherApiOptions.Resilience;

        services.AddHttpClient<IWeatherApiService, WeatherApiService>(client =>
            {
                client.BaseAddress = new Uri(weatherApiOptions.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(weatherApiOptions.TimeoutSeconds);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherApp/1.0 (.NET 10)");
            })
            .AddResilienceHandler("weather-resilience", pipeline =>
            {
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = resilience.MaxRetryAttempts,
                    BackoffType = DelayBackoffType.Exponential,
                    Delay = TimeSpan.FromSeconds(resilience.RetryDelaySeconds),
                    UseJitter = true,
                    ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                        .HandleResult(r => (int)r.StatusCode >= 500
                                           || r.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                        .Handle<TimeoutRejectedException>()
                });

                pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    SamplingDuration = TimeSpan.FromSeconds(resilience.CircuitBreakerSamplingDurationSeconds),
                    FailureRatio = resilience.CircuitBreakerFailureRatio,
                    MinimumThroughput = resilience.CircuitBreakerMinimumThroughput,
                    BreakDuration = TimeSpan.FromSeconds(resilience.CircuitBreakerBreakDurationSeconds)
                });

                pipeline.AddTimeout(new TimeoutStrategyOptions
                {
                    Timeout = TimeSpan.FromSeconds(resilience.TimeoutSeconds)
                });
            });

        return services;
    }
}