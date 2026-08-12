using FluentAssertions;
using NodaTime;
using NodaTime.Testing;
using WeatherApp.Web.Helpers;

namespace WeatherApp.UnitTests.Web;

public class StringHelperTests
{
    [Theory]
    [InlineData(20.0, "20°C")]
    [InlineData(-5.3, "-5°C")]
    [InlineData(0.0, "0°C")]
    [InlineData(25.7, "26°C")]
    public void FormatTemp_Should_Round_And_Append_Unit(double input, string expected) =>
        StringHelper.FormatTemp(input).Should().Be(expected);

    [Theory]
    [InlineData(20.0, "20°")]
    [InlineData(-5.3, "-5°")]
    public void FormatTempShort_Should_Omit_C(double input, string expected) =>
        StringHelper.FormatTempShort(input).Should().Be(expected);

    [Fact]
    public void FormatHumidity_Should_Append_Percent() =>
        StringHelper.FormatHumidity(55).Should().Be("55%");

    [Fact]
    public void FormatWind_Should_Append_Unit() =>
        StringHelper.FormatWind(4.7).Should().Be("5 км/ч");

    [Fact]
    public void FormatDayLabel_Index0_Should_Return_Today() =>
        StringHelper.FormatDayLabel("2026-08-12", 0).Should().Be("Сегодня");

    [Fact]
    public void FormatDayLabel_Index1_Should_Return_Tomorrow() =>
        StringHelper.FormatDayLabel("2026-08-13", 1).Should().Be("Завтра");

    [Fact]
    public void FormatDayLabel_Index2_Should_Return_Formatted_Date()
    {
        var result = StringHelper.FormatDayLabel("2026-08-14", 2);
        result.Should().Contain("14");
        result.Should().Contain("августа");
    }

    [Fact]
    public void GetIconUrl_Should_Prepend_Https() =>
        StringHelper.GetIconUrl("//cdn.weatherapi.com/icon.png")
            .Should().Be("https://cdn.weatherapi.com/icon.png");

    [Fact]
    public void FormatHourTime_Today_Should_Show_Time_Only()
    {
        var clock = new FakeClock(Instant.FromUtc(2026, 8, 12, 7, 0, 0));
        StringHelper.FormatHourTime("2026-08-12 14:00", clock)
            .Should().Be("14:00");
    }

    [Fact]
    public void FormatHourTime_Tomorrow_Should_Show_Date_And_Time()
    {
        var clock = new FakeClock(Instant.FromUtc(2026, 8, 12, 7, 0, 0));
        StringHelper.FormatHourTime("2026-08-13 09:00", clock)
            .Should().Be("13.08 09:00");
    }

    [Fact]
    public void FormatConnectionError_Should_Prepend_Prefix() =>
        StringHelper.FormatConnectionError("timeout")
            .Should().Be("Ошибка соединения: timeout");
}