using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using WeatherApp.Application.Interfaces;
using WeatherApp.Application.Options;
using WeatherApp.Domain.Entities;

namespace WeatherApp.Application.Features.GetWeather;

public class GetWeatherHandler(
    IWeatherApiService weatherService,
    IMemoryCache cache,
    IOptions<WeatherApiOptions> options) 
    : IRequestHandler<GetWeatherQuery, Result<WeatherAggregate>>
{
    private readonly TimeSpan _cacheTtl = TimeSpan.FromMinutes(options.Value.CacheTtlMinutes);

    public async Task<Result<WeatherAggregate>> Handle(
        GetWeatherQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"weather:{request.Lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}:{request.Lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}";

        // Проверяем кэш
        if (cache.TryGetValue(cacheKey, out Result<WeatherAggregate>? cached) && cached != null)
            return cached;

        // Параллельные запросы к двум эндпоинтам
        var currentTask = weatherService.GetCurrentWeatherAsync(
            request.Lat, request.Lon, cancellationToken);
        var forecastTask = weatherService.GetForecastAsync(
            request.Lat, request.Lon, 3, cancellationToken);

        await Task.WhenAll(currentTask, forecastTask);

        var currentResult = currentTask.Result;
        var forecastResult = forecastTask.Result;

        // Обработка ошибок
        if (!currentResult.IsSuccess)
            return Result<WeatherAggregate>.Failure(currentResult.Error!);
        if (!forecastResult.IsSuccess)
            return Result<WeatherAggregate>.Failure(forecastResult.Error!);

        // Агрегация данных из двух ответов
        var aggregate = new WeatherAggregate(
            LocationName: forecastResult.Data!.LocationName,
            Current: currentResult.Data!,
            Hourly: forecastResult.Data.Hourly,
            Daily: forecastResult.Data.Daily);

        var result = Result<WeatherAggregate>.Success(aggregate);

        // Кэшируем только успешный результат
        cache.Set(cacheKey, result, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheTtl,
            Size = 1024
        });

        return result;
    }
}