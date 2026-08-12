namespace WeatherApp.Web.Constants;

public static class Strings
{
    public const string AppName = "Погодный сервис";
    public const string PageTitle = "Прогноз погоды";
    public const string LocationPrefix = "📍 ";
    public const string UpdateTimePrefix = "Обновлено: ";

    public const string CurrentWeatherLabel = "Текущая погода";
    public const string HourlyForecastTitle = "Почасовой прогноз";
    public const string DailyForecastTitle = "Прогноз на 3 дня";

    public const string FeelsLikeLabel = "Ощущается как";
    public const string HumidityLabel = "Влажность";
    public const string WindLabel = "Ветер";
    public const string HumidityUnit = "%";
    public const string WindUnit = "км/ч";

    public const string Today = "Сегодня";
    public const string Tomorrow = "Завтра";

    public const string LoadingText = "Загрузка прогноза погоды...";
    public const string LoadingAriaLabel = "Загрузка";

    public const string ErrorTitle = "Не удалось загрузить погоду";
    public const string RetryButtonText = "🔄 Повторить запрос";
    public const string RetryingButtonText = "Повторяем запрос...";
    public const string UnknownError = "Неизвестная ошибка при получении данных";
    public const string ConnectionErrorPrefix = "Ошибка соединения: ";

    public const string NoHourlyData = "Нет данных на ближайшие часы";
}