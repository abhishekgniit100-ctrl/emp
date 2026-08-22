using System.Globalization;
using System.Net;
using System.Text.Json;
using EmployeeApi.DTOs;

namespace EmployeeApi.Services;

public class WeatherService : IWeatherService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(HttpClient httpClient, ILogger<WeatherService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public Task<WeatherForecastDto> GetForecastByCityAsync(string city, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City is required.", nameof(city));
        }

        return GetForecastByCityInternalAsync(city.Trim(), cancellationToken);
    }

    public Task<WeatherForecastDto> GetForecastByCoordinatesAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default)
    {
        ValidateCoordinates(latitude, longitude);
        return GetForecastInternalAsync(latitude, longitude, null, cancellationToken);
    }

    private async Task<WeatherForecastDto> GetForecastByCityInternalAsync(string city, CancellationToken cancellationToken)
    {
        var geocodeUrl =
            $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json";

        using var geocodeResponse = await _httpClient.GetAsync(geocodeUrl, cancellationToken);
        if (geocodeResponse.StatusCode == HttpStatusCode.NotFound)
        {
            throw new KeyNotFoundException($"No location found for '{city}'.");
        }

        geocodeResponse.EnsureSuccessStatusCode();

        await using var geocodeStream = await geocodeResponse.Content.ReadAsStreamAsync(cancellationToken);
        var geocode = await JsonSerializer.DeserializeAsync<GeocodingResponse>(geocodeStream, JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Geocoding response was empty.");

        var location = geocode.Results?.FirstOrDefault();
        if (location is null)
        {
            throw new KeyNotFoundException($"No location found for '{city}'.");
        }

        return await GetForecastInternalAsync(
            location.Latitude,
            location.Longitude,
            new WeatherLocationDto(
                location.Name,
                location.Country,
                location.Admin1,
                location.Latitude,
                location.Longitude,
                location.Timezone ?? "UTC"),
            cancellationToken);
    }

    private async Task<WeatherForecastDto> GetForecastInternalAsync(
        double latitude,
        double longitude,
        WeatherLocationDto? knownLocation,
        CancellationToken cancellationToken)
    {
        var forecastUrl =
            "https://api.open-meteo.com/v1/forecast?" +
            $"latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
            $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
            "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m,wind_direction_10m,is_day" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
            "&timezone=auto" +
            "&forecast_days=5";

        using var forecastResponse = await _httpClient.GetAsync(forecastUrl, cancellationToken);
        forecastResponse.EnsureSuccessStatusCode();

        await using var forecastStream = await forecastResponse.Content.ReadAsStreamAsync(cancellationToken);
        var forecast = await JsonSerializer.DeserializeAsync<ForecastResponse>(forecastStream, JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Forecast response was empty.");

        if (forecast.Current is null || forecast.Daily is null)
        {
            throw new InvalidOperationException("Forecast response was missing current or daily data.");
        }

        var location = knownLocation ?? new WeatherLocationDto(
            "Selected location",
            null,
            null,
            latitude,
            longitude,
            forecast.Timezone ?? "UTC");

        var current = MapCurrent(forecast.Current);
        var daily = MapDaily(forecast.Daily);

        _logger.LogInformation(
            "Fetched live weather for {Location} ({Latitude}, {Longitude})",
            location.Name,
            location.Latitude,
            location.Longitude);

        return new WeatherForecastDto(location, current, daily);
    }

    private static WeatherCurrentDto MapCurrent(CurrentWeather current)
    {
        var (condition, icon) = DescribeWeatherCode(current.WeatherCode, current.IsDay == 1);
        return new WeatherCurrentDto(
            current.Temperature2m,
            current.ApparentTemperature,
            current.RelativeHumidity2m,
            current.WindSpeed10m,
            current.WindDirection10m,
            condition,
            icon,
            current.IsDay == 1);
    }

    private static IReadOnlyList<WeatherDailyDto> MapDaily(DailyWeather daily)
    {
        var days = new List<WeatherDailyDto>();
        var count = Math.Min(
            daily.Time?.Count ?? 0,
            Math.Min(daily.Temperature2mMax?.Count ?? 0, daily.Temperature2mMin?.Count ?? 0));

        for (var i = 0; i < count; i++)
        {
            var code = daily.WeatherCode is { Count: > 0 } codes && i < codes.Count
                ? codes[i]
                : 0;
            var (condition, icon) = DescribeWeatherCode(code, true);

            days.Add(new WeatherDailyDto(
                daily.Time![i],
                daily.Temperature2mMax![i],
                daily.Temperature2mMin![i],
                condition,
                icon));
        }

        return days;
    }

    private static (string Condition, string Icon) DescribeWeatherCode(int code, bool isDay) => code switch
    {
        0 => ("Clear sky", isDay ? "☀️" : "🌙"),
        1 => ("Mainly clear", isDay ? "🌤️" : "🌙"),
        2 => ("Partly cloudy", isDay ? "⛅" : "☁️"),
        3 => ("Overcast", "☁️"),
        45 or 48 => ("Fog", "🌫️"),
        51 or 53 or 55 => ("Drizzle", "🌦️"),
        56 or 57 => ("Freezing drizzle", "🌧️"),
        61 or 63 or 65 => ("Rain", "🌧️"),
        66 or 67 => ("Freezing rain", "🌧️"),
        71 or 73 or 75 => ("Snow", "❄️"),
        77 => ("Snow grains", "❄️"),
        80 or 81 or 82 => ("Rain showers", "🌦️"),
        85 or 86 => ("Snow showers", "🌨️"),
        95 => ("Thunderstorm", "⛈️"),
        96 or 99 => ("Thunderstorm with hail", "⛈️"),
        _ => ("Unknown", "🌡️")
    };

    private static void ValidateCoordinates(double latitude, double longitude)
    {
        if (latitude is < -90 or > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");
        }

        if (longitude is < -180 or > 180)
        {
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");
        }
    }

    private sealed class GeocodingResponse
    {
        public List<GeocodingResult>? Results { get; set; }
    }

    private sealed class GeocodingResult
    {
        public string Name { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string? Admin1 { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Timezone { get; set; }
    }

    private sealed class ForecastResponse
    {
        public string? Timezone { get; set; }
        public CurrentWeather? Current { get; set; }
        public DailyWeather? Daily { get; set; }
    }

    private sealed class CurrentWeather
    {
        public double Temperature2m { get; set; }
        public double ApparentTemperature { get; set; }
        public int RelativeHumidity2m { get; set; }
        public int WeatherCode { get; set; }
        public double WindSpeed10m { get; set; }
        public int WindDirection10m { get; set; }
        public int IsDay { get; set; }
    }

    private sealed class DailyWeather
    {
        public List<string>? Time { get; set; }
        public List<int>? WeatherCode { get; set; }
        public List<double>? Temperature2mMax { get; set; }
        public List<double>? Temperature2mMin { get; set; }
    }
}
