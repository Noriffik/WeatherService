using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Models;

public sealed record WeatherApiLocation(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("region")] string Region,
    [property: JsonPropertyName("country")] string Country,
    [property: JsonPropertyName("lat")] double Lat,
    [property: JsonPropertyName("lon")] double Lon,
    [property: JsonPropertyName("tz_id")] string TimeZoneId,
    [property: JsonPropertyName("localtime_epoch")] long LocalTimeEpoch,
    [property: JsonPropertyName("localtime")] string LocalTime
);