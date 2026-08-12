using System.Globalization;
using NodaTime;
using WeatherApp.Web.Constants;

namespace WeatherApp.Web.Helpers;

public class StringHelper
{
    private static readonly CultureInfo RussianCulture = new("ru-RU");

    public static string FormatTemp(double tempC) =>
        $"{tempC.ToString("F0", RussianCulture)}°C";

    public static string FormatTempShort(double tempC) =>
        $"{tempC.ToString("F0", RussianCulture)}°";

    public static string FormatHumidity(int humidity) =>
        $"{humidity}{Strings.HumidityUnit}";
    
    public static string FormatWind(double windKph) =>
        $"{windKph.ToString("F0", RussianCulture)} {Strings.WindUnit}";
    
    public static string FormatHourTime(string timeString, IClock? clock = null)
    {
        var time = DateTime.Parse(timeString);
        var now = clock?.GetCurrentInstant().ToDateTimeUtc() ?? DateTime.UtcNow;

        return time.Date == now.Date
            ? time.ToString("HH:mm", RussianCulture)
            : time.ToString("dd.MM HH:mm", RussianCulture);
    }

    public static string FormatDayLabel(string dateString, int index)
    {
        return index switch
        {
            0 => Strings.Today,
            1 => Strings.Tomorrow,
            _ => DateTime.Parse(dateString).ToString("dddd, dd MMMM", RussianCulture)
        };
    }

    public static string FormatUpdateTime(DateTime dateTime) => dateTime.ToString("HH:mm", RussianCulture);

    public static string FormatPageTitle(string locationName) => $"{Strings.PageTitle} {locationName}";
    public static string FormatLocation(string locationName) => $"{Strings.LocationPrefix}{locationName}";

    public static string FormatUpdateTimeLabel(string time) => $"{Strings.UpdateTimePrefix}{time}";

    public static string FormatConnectionError(string message) => $"{Strings.ConnectionErrorPrefix}{message}";

    public static string GetIconUrl(string iconPath) => $"https:{iconPath}";
}