using System.Net;
using System.Text.Json;
using FluentAssertions;
using Microsoft.Extensions.Options;
using NodaTime;
using NodaTime.Testing;
using WeatherApp.Application.Options;
using WeatherApp.Infrastructure.Services;
using WeatherApp.UnitTests.Fixtures;

namespace WeatherApp.UnitTests.Infrastructure;

public class WeatherApiServiceTests
{
    private static readonly Instant FixedInstant = Instant.FromUtc(2026, 8, 12, 7, 0, 0);
    
    private WeatherApiService CreateService(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.weatherapi.com")
        };

        var options = Options.Create(new WeatherApiOptions
        {
            Key = "test-key",
            BaseUrl = "https://api.weatherapi.com"
        });

        var clock = new FakeClock(FixedInstant);

        return new WeatherApiService(httpClient, options, clock);
    }
    
    [Fact]
    public async Task GetCurrentWeather_Should_Map_All_Fields()
    {
        // Arrange
        var responseJson = JsonSerializer.Serialize(TestDataFactory.CreateForecastApiResponse(
            currentTempC: 25.3));
        var handler = new MockHttpHandler(responseJson);
        var service = CreateService(handler);

        // Act
        var result = await service.GetCurrentWeatherAsync(55.75, 37.61, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.TempC.Should().Be(25.3);
        result.Data.ConditionText.Should().Be("Sunny");
        result.Data.FeelsLikeC.Should().Be(18.5);
        result.Data.Humidity.Should().Be(55);
        result.Data.WindKph.Should().Be(4.7);
    }
    
    [Fact]
    public async Task GetForecast_Should_Filter_Past_Hours_For_Moscow()
    {
        // Arrange
        var response = TestDataFactory.CreateForecastApiResponse(
            hours:
            [
                ("2026-08-12 08:00", 18.0),
                ("2026-08-12 09:00", 19.0),
                ("2026-08-12 10:00", 20.0),
                ("2026-08-12 11:00", 21.0),
                ("2026-08-12 14:00", 24.0),
                ("2026-08-12 23:00", 17.0),
            ],
            days: [("2026-08-12", 29.7, 15.9)]);

        var handler = new MockHttpHandler(JsonSerializer.Serialize(response));
        var service = CreateService(handler);

        // Act
        var result = await service.GetForecastAsync(55.75, 37.61, 3, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Hourly.Should().HaveCount(3);
        result.Data.Hourly.Select(h => h.Time).Should().ContainInOrder(
            "2026-08-12 11:00",
            "2026-08-12 14:00",
            "2026-08-12 23:00");
    }

    [Fact]
    public async Task GetForecast_Should_Include_Tomorrow_Hours()
    {
        // Arrange
        var response = TestDataFactory.CreateForecastApiResponse(
            hours:
            [
                ("2026-08-12 11:00", 21.0),
                ("2026-08-13 00:00", 16.0),
                ("2026-08-13 12:00", 25.0),
            ],
            days:
            [
                ("2026-08-12", 29.7, 15.9),
                ("2026-08-13", 28.0, 14.0),
            ]);

        var handler = new MockHttpHandler(JsonSerializer.Serialize(response));
        var service = CreateService(handler);

        // Act
        var result = await service.GetForecastAsync(55.75, 37.61, 3, CancellationToken.None);

        // Assert
        result.Data!.Hourly.Should().HaveCount(6);
        result.Data.Hourly.Last().Time.Should().Be("2026-08-13 12:00");
    }
    
    [Fact]
    public async Task GetForecast_Should_Map_All_Days()
    {
        // Arrange
        var response = TestDataFactory.CreateForecastApiResponse(
            days:
            [
                ("2026-08-12", 29.7, 15.9),
                ("2026-08-13", 28.0, 14.0),
                ("2026-08-14", 26.5, 13.2),
            ]);

        var handler = new MockHttpHandler(JsonSerializer.Serialize(response));
        var service = CreateService(handler);

        // Act
        var result = await service.GetForecastAsync(55.75, 37.61, 3, CancellationToken.None);

        // Assert
        result.Data!.Daily.Should().HaveCount(3);
        result.Data.Daily[0].MaxTempC.Should().Be(29.7);
        result.Data.Daily[2].MinTempC.Should().Be(13.2);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, "401")]
    [InlineData(HttpStatusCode.Forbidden, "403")]
    [InlineData(HttpStatusCode.InternalServerError, "500")]
    [InlineData(HttpStatusCode.TooManyRequests, "429")]
    public async Task GetCurrentWeather_Should_Return_Failure_On_HttpError(HttpStatusCode statusCode, string expectedCode)
    {
        // Arrange
        var handler = new MockHttpHandler("", statusCode);
        var service = CreateService(handler);

        // Act
        var result = await service.GetCurrentWeatherAsync(55.75, 37.61, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain(expectedCode);
    }

    [Fact]
    public async Task GetForecast_Should_Build_Url_With_InvariantCulture_Coordinates()
    {
        // Arrange
        var capturedUrl = string.Empty;
        var handler = new MockHttpHandler(
            JsonSerializer.Serialize(TestDataFactory.CreateForecastApiResponse()),
            onRequest: url => capturedUrl = url);
        var service = CreateService(handler);

        // Act
        await service.GetForecastAsync(55.7558, 37.6173, 3, CancellationToken.None);

        // Assert: запятая НЕ используется как десятичный разделитель
        capturedUrl.Should().Contain("q=55.7558,37.6173");
        capturedUrl.Should().NotContain("55,7558");
        capturedUrl.Should().Contain("&days=3");
        capturedUrl.Should().StartWith("/v1/forecast.json");
    }
}