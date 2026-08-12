using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using NSubstitute;
using WeatherApp.Application.Features.GetWeather;
using WeatherApp.Application.Interfaces;
using WeatherApp.Application.Options;
using WeatherApp.Domain.Entities;
using WeatherApp.UnitTests.Fixtures;

namespace WeatherApp.UnitTests.Application;

public class GetWeatherHandlerTests: IDisposable
{
    private readonly IWeatherApiService _service;
    private readonly MemoryCache _cache;
    private readonly GetWeatherHandler _handler;

    public GetWeatherHandlerTests()
    {
        _service = Substitute.For<IWeatherApiService>();
        _cache = new MemoryCache(new MemoryCacheOptions());

        var options = Options.Create(new WeatherApiOptions
        {
            Key = "test-key",
            CacheTtlMinutes = 15
        });

        _handler = new GetWeatherHandler(_service, _cache, options);
    }

    public void Dispose() => _cache.Dispose();

    [Fact]
    public async Task Handle_Should_Cache_Successful_Result()
    {
        // Arrange
        SetupSuccessfulResponses();

        // Act
        var result1 = await ExecuteQuery();
        var result2 = await ExecuteQuery();

        // Assert
        result1.IsSuccess.Should().BeTrue();
        result2.IsSuccess.Should().BeTrue();
        await VerifyServiceCalledOnce();
    }

    [Fact]
    public async Task Handle_Should_Not_Cache_Failure()
    {
        // Arrange
        _service.GetCurrentWeatherAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>())
            .Returns(Result<Domain.Entities.CurrentWeather>.Failure("API Error"));
        _service.GetForecastAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(Result<ForecastData>.Success(TestDataFactory.CreateForecastData()));

        // Act
        await ExecuteQuery();
        await ExecuteQuery();

        // Assert — сервис вызван дважды, ошибки не кэшируются
        await _service.Received(2).GetCurrentWeatherAsync(
            Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Should_Return_Cached_Data_Without_Service_Call()
    {
        // Arrange
        SetupSuccessfulResponses();
        await ExecuteQuery();

        // Act
        var result = await ExecuteQuery();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.LocationName.Should().Be("Moscow");
        await VerifyServiceCalledOnce();
    }

    [Fact]
    public async Task Handle_Should_Aggregate_Current_And_Forecast()
    {
        // Arrange
        var current = TestDataFactory.CreateCurrentWeather(tempC: 25.5);
        var forecast = TestDataFactory.CreateForecastData(
            location: "Saint Petersburg",
            daily: [TestDataFactory.CreateDailyForecast(maxTempC: 30)]);

        _service.GetCurrentWeatherAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>())
            .Returns(Result<CurrentWeather>.Success(current));
        _service.GetForecastAsync(Arg.Any<double>(), Arg.Any<double>(), 3, Arg.Any<CancellationToken>())
            .Returns(Result<ForecastData>.Success(forecast));

        // Act
        var result = await ExecuteQuery();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Current.TempC.Should().Be(25.5);
        result.Data.LocationName.Should().Be("Saint Petersburg");
        result.Data.Daily.Should().HaveCount(1);
        result.Data.Daily[0].MaxTempC.Should().Be(30);
    }

    [Fact]
    public async Task Handle_Should_Pass_Days_3_To_Forecast()
    {
        // Arrange
        SetupSuccessfulResponses();

        // Act
        await ExecuteQuery();

        // Assert
        await _service.Received(1).GetForecastAsync(
            Arg.Any<double>(), Arg.Any<double>(), 3, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Should_Return_Failure_When_Current_Fails()
    {
        // Arrange
        _service.GetCurrentWeatherAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>())
            .Returns(Result<Domain.Entities.CurrentWeather>.Failure("current.json returned 403"));
        _service.GetForecastAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(Result<ForecastData>.Success(TestDataFactory.CreateForecastData()));

        // Act
        var result = await ExecuteQuery();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("403");
    }

    [Fact]
    public async Task Handle_Should_Return_Failure_When_Forecast_Fails()
    {
        // Arrange
        _service.GetCurrentWeatherAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>())
            .Returns(Result<Domain.Entities.CurrentWeather>.Success(TestDataFactory.CreateCurrentWeather()));
        _service.GetForecastAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(Result<ForecastData>.Failure("forecast.json returned 500"));

        // Act
        var result = await ExecuteQuery();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("500");
    }

    [Fact]
    public async Task Handle_Should_Prefer_Current_Error_Over_Forecast_Error()
    {
        // Arrange
        _service.GetCurrentWeatherAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>())
            .Returns(Result<Domain.Entities.CurrentWeather>.Failure("Current failed"));
        _service.GetForecastAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(Result<ForecastData>.Failure("Forecast failed"));

        // Act
        var result = await ExecuteQuery();

        // Assert
        result.Error.Should().Be("Current failed");
    }

    private void SetupSuccessfulResponses()
    {
        _service.GetCurrentWeatherAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>())
            .Returns(Result<CurrentWeather>.Success(TestDataFactory.CreateCurrentWeather()));
        _service.GetForecastAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns(Result<ForecastData>.Success(TestDataFactory.CreateForecastData()));
    }

    private Task<Result<WeatherAggregate>> ExecuteQuery() =>
        _handler.Handle(new GetWeatherQuery(55.7558, 37.6173), CancellationToken.None);

    private async Task VerifyServiceCalledOnce()
    {
        await _service.Received(1).GetCurrentWeatherAsync(
            Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>());
        await _service.Received(1).GetForecastAsync(
            Arg.Any<double>(), Arg.Any<double>(), 3, Arg.Any<CancellationToken>());
    }
}
