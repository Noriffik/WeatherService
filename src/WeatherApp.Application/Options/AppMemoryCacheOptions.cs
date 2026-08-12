using System.ComponentModel.DataAnnotations;

namespace WeatherApp.Application.Options;

public sealed class AppMemoryCacheOptions
{
    public const string SectionName = "MemoryCache";

    /// <summary>Максимальный размер кэша в байтах.</summary>
    [Range(1024, 1073741824)]
    public long SizeLimitBytes { get; init; } = 1_048_576; // 1 MB

    /// <summary>Процент записей, удаляемых при превышении лимита.</summary>
    [Range(0.0, 1.0)]
    public double CompactionPercentage { get; init; } = 0.2;
}