using System.ComponentModel.DataAnnotations;

namespace WeatherApp.Application.Options;

public sealed class WeatherApiOptions
{
    public const string SectionName = "WeatherApi";

    [Required]
    public string Key { get; init; } = string.Empty;
    
    [Required]
    public string VersionPath { get; init; } = "/v1";

    [Required]
    public string BaseUrl { get; init; } = "https://api.weatherapi.com";

    [Range(1, 300)]
    public int TimeoutSeconds { get; init; } = 30;

    [Range(1, 1440)]
    public int CacheTtlMinutes { get; init; } = 15;

    public ResilienceOptions Resilience { get; init; } = new();
}