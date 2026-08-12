using MediatR;
using WeatherApp.Domain.Entities;

namespace WeatherApp.Application.Features.GetWeather;

public record GetWeatherQuery(double Lat, double Lon) : IRequest<Result<WeatherAggregate>>;