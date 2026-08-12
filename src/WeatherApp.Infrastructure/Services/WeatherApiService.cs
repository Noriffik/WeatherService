using System.Globalization;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using NodaTime;
using WeatherApp.Application.Features.GetWeather;
using WeatherApp.Application.Interfaces;
using WeatherApp.Application.Options;
using WeatherApp.Domain.Entities;
using WeatherApp.Infrastructure.Models;

namespace WeatherApp.Infrastructure.Services;

public class WeatherApiService : IWeatherApiService
{
    private readonly HttpClient _http;
    private readonly WeatherApiOptions _options;
    private readonly IClock _clock;
    
    private const string HttpClientName = "WeatherApiClient";
    
    private const string WeatherApiKeyIsNotConfiguredErrorMessage = "WeatherApi:Key is not configured";
    private const string WeatherApiVersionPathNotConfiguredErrorMessage = "WeatherApi:Version is not configured";
    private const string? HttpclientBaseAddressIsNotConfiguredErrorMessage = "HttpClient BaseAddress is not configured";
    private const string FailedToDeserializeWeatherApiResponseMessage = "Failed to deserialize WeatherAPI response";

    public WeatherApiService(HttpClient http, IOptions<WeatherApiOptions> options, IClock clock)
    {
        _http = http;
        _options = options.Value;
        _clock = clock;
        if (string.IsNullOrWhiteSpace(_options.Key)) 
            throw new InvalidOperationException(WeatherApiKeyIsNotConfiguredErrorMessage);
        if(string.IsNullOrWhiteSpace(_options.VersionPath))
                      throw new InvalidOperationException(WeatherApiVersionPathNotConfiguredErrorMessage);
        if (_http.BaseAddress == null)
            throw new InvalidOperationException(HttpclientBaseAddressIsNotConfiguredErrorMessage);


        if (_http.BaseAddress == null)
            throw new InvalidOperationException($"BaseAddress for {HttpClientName} is not configured");
    }

    public async Task<Result<CurrentWeather>> GetCurrentWeatherAsync(
        double lat, double lon, CancellationToken ct)
    {
        try
        {
            var url = BuildUrl(_options.VersionPath,"current.json",_options.Key, lat, lon);
            var response = await _http.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
                return Result<CurrentWeather>.Failure(
                    $"current.json returned {(int)response.StatusCode}: {response.ReasonPhrase}");

            var dto = await response.Content.ReadFromJsonAsync<WeatherApiCurrentResponse>(ct);
            if (dto == null)
                return Result<CurrentWeather>.Failure("Failed to deserialize current.json response");

            return Result<CurrentWeather>.Success(MapCurrent(dto.Current));
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            return Result<CurrentWeather>.Failure($"Current weather request failed: {ex.Message}");
        }
    }
    
    public async Task<Result<ForecastData>> GetForecastAsync(double lat, double lon, int days, CancellationToken ct)
    {
        try
        {
            var url = BuildUrl(_options.VersionPath, "forecast.json", _options.Key, lat, lon, days);
            var response = await _http.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
                return Result<ForecastData>.Failure(
                    $"forecast.json returned {(int)response.StatusCode}: {response.ReasonPhrase}");

            var dto = await response.Content.ReadFromJsonAsync<WeatherApiForecastResponse>(ct);
            if (dto == null)
                return Result<ForecastData>.Failure("Failed to deserialize forecast.json response");

            return Result<ForecastData>.Success(MapForecast(dto));
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex)
        {
            return Result<ForecastData>.Failure($"Forecast request failed: {ex.Message}");
        }
    }

    private static string BuildUrl(string versionPath, string endpoint, string apiKey, double lat, double lon, int? days = null)
    {
        var coords = string.Create(CultureInfo.InvariantCulture, $"{lat},{lon}");
        var url = $"{versionPath}/{endpoint}?key={apiKey}&q={coords}&aqi=no";

        if (days.HasValue)
            url += string.Create(CultureInfo.InvariantCulture, $"&days={days.Value}");

        return url;
    }
    
    private static CurrentWeather MapCurrent(WeatherApiCurrent current) =>
        new(
            TempC: current.TempC,
            ConditionText: current.Condition.Text,
            ConditionIcon: current.Condition.Icon,
            FeelsLikeC: current.FeelsLikeC,
            Humidity: current.Humidity,
            WindKph: current.WindKph);
    
    private ForecastData MapForecast(WeatherApiForecastResponse dto)
    {
        var moscowZone = DateTimeZoneProviders.Tzdb["Europe/Moscow"];
        var nowMoscow = _clock.GetCurrentInstant().InZone(moscowZone).LocalDateTime;

        var hourly = dto.Forecast.ForecastDay
            .Take(2) // Сегодня + завтра
            .SelectMany(d => d.Hour)
            .Where(h => LocalDateTime.FromDateTime(DateTime.Parse(h.Time)) > nowMoscow)
            .Select(h => new HourlyForecast(h.Time, h.TempC, h.Condition.Icon, h.Condition.Text))
            .ToList();

        var daily = dto.Forecast.ForecastDay
            .Select(d => new DailyForecast(
                d.Date, d.Day.MaxTempC, d.Day.MinTempC,
                d.Day.Condition.Text, d.Day.Condition.Icon))
            .ToList();

        return new ForecastData(dto.Location.Name, hourly, daily);
    }
}