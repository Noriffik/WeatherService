namespace WeatherApp.Domain.Entities;

public record WeatherAggregate(string LocationName, CurrentWeather Current, List<HourlyForecast> Hourly, List<DailyForecast> Daily);