using EmployeeApi.DTOs;

namespace EmployeeApi.Services;

public interface IWeatherService
{
    Task<WeatherForecastDto> GetForecastByCityAsync(string city, CancellationToken cancellationToken = default);

    Task<WeatherForecastDto> GetForecastByCoordinatesAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default);
}
