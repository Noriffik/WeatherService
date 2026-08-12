using System.ComponentModel.DataAnnotations;

namespace WeatherApp.Application.Options;

public sealed class ResilienceOptions
{
    [Range(0, 10)]
    public int MaxRetryAttempts { get; init; } = 3;

    [Range(0.1, 60)]
    public double RetryDelaySeconds { get; init; } = 1;

    [Range(1, 300)]
    public int CircuitBreakerSamplingDurationSeconds { get; init; } = 30;

    [Range(0.01, 1.0)]
    public double CircuitBreakerFailureRatio { get; init; } = 0.5;

    [Range(1, 1000)]
    public int CircuitBreakerMinimumThroughput { get; init; } = 10;

    [Range(1, 300)]
    public int CircuitBreakerBreakDurationSeconds { get; init; } = 15;

    [Range(1, 300)]
    public int TimeoutSeconds { get; init; } = 10;
}