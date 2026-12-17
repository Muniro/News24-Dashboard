using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace News24.Services
{

public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherDto> GetWeatherAsync(
        CancellationToken cancellationToken)
    {
        const string url =
            "https://api.open-meteo.com/v1/forecast" +
            "?latitude=50.8225&longitude=-0.1372" +
            "&current=temperature_2m,weather_code" +
            "&timezone=Europe%2FLondon";

        var response = await _httpClient.GetStringAsync(
            url, cancellationToken);

        using var document = JsonDocument.Parse(response);

        var current = document.RootElement
            .GetProperty("current");

        var temperature = current
            .GetProperty("temperature_2m").GetDouble();

        var weatherCode = current
            .GetProperty("weather_code").GetInt32();

        var (condition, description) = MapWeather(weatherCode);

        return new WeatherDto(
            "Brighton",
            temperature,
            condition,
            description
        );
    }

    private static (string Condition, string Description)
        MapWeather(int code)
    {
        return code switch
        {
            0 => ("sunny", "Clear sky"),
            1 => ("partlyCloudy", "Mainly clear"),
            2 => ("partlyCloudy", "Partly cloudy"),
            3 => ("cloudy", "Overcast"),

            45 or 48 => ("foggy", "Foggy"),

            51 or 53 or 55 => ("rainy", "Drizzle"),

            56 or 57 => ("sleet", "Freezing drizzle"),

            61 or 63 or 65 => ("rainy", "Rain"),

            66 or 67 => ("sleet", "Freezing rain"),

            71 or 73 or 75 or 77 => ("snow", "Snow"),

            80 or 81 or 82 => ("rainy", "Rain showers"),

            85 or 86 => ("snow", "Snow showers"),

            95 or 96 or 99 => ("storm", "Thunderstorm"),

            _ => ("unknown", "Unknown conditions")
        };
    }
}
}
