using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Models;

public sealed record WeatherApiCurrentResponse(
    [property: JsonPropertyName("location")] WeatherApiLocation Location,
    [property: JsonPropertyName("current")] WeatherApiCurrent Current
);