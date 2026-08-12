namespace WeatherApp.Application.Features.GetWeather;

public record Result<T>(T? Data, bool IsSuccess, string? Error)
{
    public static Result<T> Success(T data) => new(data, true, null);
    public static Result<T> Failure(string error) => new(default, false, error);
}