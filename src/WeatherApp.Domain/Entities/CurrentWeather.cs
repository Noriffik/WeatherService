namespace WeatherApp.Domain.Entities;

public record CurrentWeather(double TempC, string ConditionText, string ConditionIcon, double FeelsLikeC,
    int Humidity, double WindKph);
    
public record ForecastData(string LocationName, List<HourlyForecast> Hourly, List<DailyForecast> Daily);