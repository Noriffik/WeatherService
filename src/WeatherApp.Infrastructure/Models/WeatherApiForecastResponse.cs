using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Models;

public sealed record WeatherApiForecastResponse(
    [property: JsonPropertyName("location")] WeatherApiLocation Location,
    [property: JsonPropertyName("current")] WeatherApiCurrent Current,
    [property: JsonPropertyName("forecast")] WeatherApiForecast Forecast
);