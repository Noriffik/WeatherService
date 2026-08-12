using WeatherApp.Domain.Entities;
using WeatherApp.Infrastructure.Models;

namespace WeatherApp.UnitTests.Fixtures;

public static class TestDataFactory
{
    public static CurrentWeather CreateCurrentWeather(
        double tempC = 20.0,
        string text = "Sunny",
        string icon = "//cdn.weatherapi.com/weather/64x64/day/113.png",
        double feelsLike = 18.5,
        int humidity = 55,
        double windKph = 4.7) =>
        new(tempC, text, icon, feelsLike, humidity, windKph);

    public static HourlyForecast CreateHourlyForecast(
        string time = "2026-08-12 14:00",
        double tempC = 22.0,
        string icon = "//cdn.weatherapi.com/weather/64x64/day/113.png",
        string text = "Sunny") =>
        new(time, tempC, icon, text);

    public static DailyForecast CreateDailyForecast(
        string date = "2026-08-12",
        double maxTempC = 29.7,
        double minTempC = 15.9,
        string text = "Sunny",
        string icon = "//cdn/weatherapi.com/weather/64x64/day/113.png") =>
        new(date, maxTempC, minTempC, text, icon);

    public static WeatherAggregate CreateWeatherAggregate(
        string location = "Moscow",
        CurrentWeather? current = null,
        List<HourlyForecast>? hourly = null,
        List<DailyForecast>? daily = null) =>
        new(
            location,
            current ?? CreateCurrentWeather(),
            hourly ?? [CreateHourlyForecast()],
            daily ?? [CreateDailyForecast()]);

    public static ForecastData CreateForecastData(
        string location = "Moscow",
        List<HourlyForecast>? hourly = null,
        List<DailyForecast>? daily = null) =>
        new(location, hourly ?? [], daily ?? []);

    /// <summary>Создаёт полный ответ forecast.json с заданными часами</summary>
    public static WeatherApiForecastResponse CreateForecastApiResponse(
        string locationName = "Moscow",
        double currentTempC = 20.0,
        List<(string Time, double TempC)>? hours = null,
        List<(string Date, double MaxC, double MinC)>? days = null)
    {
        var hourDtos = (hours ?? [("2026-08-12 14:00", 22.0)])
            .Select(h => new WeatherApiHour(
                TimeEpoch: 0, Time: h.Time, TempC: h.TempC, TempF: 0,
                IsDay: 1, Condition: new WeatherApiCondition("Sunny", "//cdn/icon.png", 1000),
                WindMph: 0, WindKph: 0, WindDegree: 0, WindDir: "N",
                PressureMb: 0, PressureIn: 0, PrecipMm: 0, PrecipIn: 0,
                SnowCm: 0, Humidity: 50, Cloud: 0,
                FeelsLikeC: 0, FeelsLikeF: 0, WindChillC: 0, WindChillF: 0,
                HeatIndexC: 0, HeatIndexF: 0, DewPointC: 0, DewPointF: 0,
                WillItRain: 0, ChanceOfRain: 0, WillItSnow: 0, ChanceOfSnow: 0,
                VisKm: 10, VisMiles: 6, GustMph: 0, GustKph: 0, Uv: 0,
                WetBulbC: 0, WetBulbF: 0))
            .ToList();

        var dayDtos = (days ?? [("2026-08-12", 29.7, 15.9)])
            .Select(d => new WeatherApiForecastDay(
                Date: d.Date, DateEpoch: 0,
                Day: new WeatherApiDayDetail(
                    MaxTempC: d.MaxC, MaxTempF: 0, MinTempC: d.MinC, MinTempF: 0,
                    AvgTempC: 0, AvgTempF: 0, MaxWindMph: 0, MaxWindKph: 0,
                    TotalPrecipMm: 0, TotalPrecipIn: 0, TotalSnowCm: 0,
                    AvgVisKm: 10, AvgVisMiles: 6, AvgHumidity: 50,
                    DailyWillItRain: 0, DailyChanceOfRain: 0,
                    DailyWillItSnow: 0, DailyChanceOfSnow: 0,
                    Condition: new WeatherApiCondition("Sunny", "//cdn/icon.png", 1000),
                    Uv: 0, AvgWetBulbC: 0, AvgWetBulbF: 0,
                    MaxWetBulbC: 0, MaxWetBulbF: 0),
                Astro: new WeatherApiAstro("06:00 AM", "09:00 PM", "", "", "", 0, 0, 0),
                Hour: hourDtos))
            .ToList();

        return new WeatherApiForecastResponse(
            Location: new WeatherApiLocation(locationName, "Region", "Country", 55.75, 37.61, "Europe/Moscow", 0, ""),
            Current: new WeatherApiCurrent(
                LastUpdatedEpoch: 0, LastUpdated: "", TempC: currentTempC, TempF: 0,
                IsDay: 1, Condition: new WeatherApiCondition("Sunny", "//cdn/icon.png", 1000),
                WindMph: 0, WindKph: 4.7, WindDegree: 0, WindDir: "N",
                PressureMb: 0, PressureIn: 0, PrecipMm: 0, PrecipIn: 0,
                Humidity: 55, Cloud: 0,
                FeelsLikeC: 18.5, FeelsLikeF: 0, WindChillC: 0, WindChillF: 0,
                HeatIndexC: 0, HeatIndexF: 0, DewPointC: 0, DewPointF: 0,
                VisKm: 10, VisMiles: 6, Uv: 0, GustMph: 0, GustKph: 0,
                WillItRain: 0, ChanceOfRain: 0, WillItSnow: 0, ChanceOfSnow: 0,
                WetBulbC: 0, WetBulbF: 0),
            Forecast: new WeatherApiForecast(ForecastDay: dayDtos));
    }
}