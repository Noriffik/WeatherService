using WeatherApp.Application.Features.GetWeather;
using WeatherApp.Domain.Entities;

namespace WeatherApp.Application.Interfaces;

public interface IWeatherApiService
{
    /// <summary>Текущая погода (GET /v1/current.json)</summary>
    Task<Result<CurrentWeather>> GetCurrentWeatherAsync(double lat, double lon, CancellationToken ct);

    /// <summary>Прогноз на N дней (GET /v1/forecast.json)</summary>
    Task<Result<ForecastData>> GetForecastAsync(double lat, double lon, int days, CancellationToken ct);
}