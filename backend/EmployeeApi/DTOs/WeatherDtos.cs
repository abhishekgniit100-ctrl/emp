namespace EmployeeApi.DTOs;

public record WeatherCurrentDto(
    double TemperatureC,
    double ApparentTemperatureC,
    int HumidityPercent,
    double WindSpeedKmh,
    int WindDirectionDegrees,
    string Condition,
    string ConditionIcon,
    bool IsDay);

public record WeatherDailyDto(
    string Date,
    double TemperatureMaxC,
    double TemperatureMinC,
    string Condition,
    string ConditionIcon);

public record WeatherLocationDto(
    string Name,
    string? Country,
    string? Admin1,
    double Latitude,
    double Longitude,
    string Timezone);

public record WeatherForecastDto(
    WeatherLocationDto Location,
    WeatherCurrentDto Current,
    IReadOnlyList<WeatherDailyDto> Daily);
