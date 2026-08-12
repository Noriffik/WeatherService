namespace WeatherApp.Domain.Entities;

public record HourlyForecast(string Time, double TempC, string ConditionIcon, string ConditionText);