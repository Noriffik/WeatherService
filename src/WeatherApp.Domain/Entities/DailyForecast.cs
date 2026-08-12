namespace WeatherApp.Domain.Entities;

public record DailyForecast(string Date, double MaxTempC, double MinTempC, string ConditionText, string ConditionIcon);