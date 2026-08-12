using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Models;

public sealed record WeatherApiAstro(
    [property: JsonPropertyName("sunrise")] string Sunrise,
    [property: JsonPropertyName("sunset")] string Sunset,
    [property: JsonPropertyName("moonrise")] string Moonrise,
    [property: JsonPropertyName("moonset")] string Moonset,
    [property: JsonPropertyName("moon_phase")] string MoonPhase,
    [property: JsonPropertyName("moon_illumination")] int MoonIllumination,
    [property: JsonPropertyName("is_moon_up")] int IsMoonUp,
    [property: JsonPropertyName("is_sun_up")] int IsSunUp
);