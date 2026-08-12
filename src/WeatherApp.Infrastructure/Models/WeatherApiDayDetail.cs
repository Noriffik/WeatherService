using System.Text.Json.Serialization;

namespace WeatherApp.Infrastructure.Models;

public sealed record WeatherApiDayDetail(
    [property: JsonPropertyName("maxtemp_c")] double MaxTempC,
    [property: JsonPropertyName("maxtemp_f")] double MaxTempF,
    [property: JsonPropertyName("mintemp_c")] double MinTempC,
    [property: JsonPropertyName("mintemp_f")] double MinTempF,
    [property: JsonPropertyName("avgtemp_c")] double AvgTempC,
    [property: JsonPropertyName("avgtemp_f")] double AvgTempF,
    [property: JsonPropertyName("maxwind_mph")] double MaxWindMph,
    [property: JsonPropertyName("maxwind_kph")] double MaxWindKph,
    [property: JsonPropertyName("totalprecip_mm")] double TotalPrecipMm,
    [property: JsonPropertyName("totalprecip_in")] double TotalPrecipIn,
    [property: JsonPropertyName("totalsnow_cm")] double TotalSnowCm,
    [property: JsonPropertyName("avgvis_km")] double AvgVisKm,
    [property: JsonPropertyName("avgvis_miles")] double AvgVisMiles,
    [property: JsonPropertyName("avghumidity")] int AvgHumidity,
    [property: JsonPropertyName("daily_will_it_rain")] int DailyWillItRain,
    [property: JsonPropertyName("daily_chance_of_rain")] int DailyChanceOfRain,
    [property: JsonPropertyName("daily_will_it_snow")] int DailyWillItSnow,
    [property: JsonPropertyName("daily_chance_of_snow")] int DailyChanceOfSnow,
    [property: JsonPropertyName("condition")] WeatherApiCondition Condition,
    [property: JsonPropertyName("uv")] double Uv,
    [property: JsonPropertyName("avgwetbulb_c")] double AvgWetBulbC,
    [property: JsonPropertyName("avgwetbulb_f")] double AvgWetBulbF,
    [property: JsonPropertyName("maxwetbulb_c")] double MaxWetBulbC,
    [property: JsonPropertyName("maxwetbulb_f")] double MaxWetBulbF
);