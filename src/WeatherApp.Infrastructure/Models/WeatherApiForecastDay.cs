using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Models;

public sealed record WeatherApiForecastDay(
    [property: JsonPropertyName("date")] string Date,
    [property: JsonPropertyName("date_epoch")] long DateEpoch,
    [property: JsonPropertyName("day")] WeatherApiDayDetail Day,
    [property: JsonPropertyName("astro")] WeatherApiAstro Astro,
    [property: JsonPropertyName("hour")] IReadOnlyList<WeatherApiHour> Hour
);