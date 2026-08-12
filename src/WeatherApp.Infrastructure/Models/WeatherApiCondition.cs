using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Models;

public sealed record WeatherApiCondition(
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("icon")] string Icon,
    [property: JsonPropertyName("code")] int Code
);