using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Models;

public sealed record WeatherApiForecast(
    [property: JsonPropertyName("forecastday")] IReadOnlyList<WeatherApiForecastDay> ForecastDay
);