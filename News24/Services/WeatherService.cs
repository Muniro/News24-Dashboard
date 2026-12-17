using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;


namespace News24.Services
{

public class WeatherService : IWeatherService
{

private readonly HttpClient _httpClient;
private readonly WeatherApiOptions _options;


   public WeatherService(
    HttpClient httpClient,
    IOptions<WeatherApiOptions> options)
{
    _httpClient = httpClient;
    _options = options.Value;
}
    public async Task<WeatherDto> GetWeatherAsync(
        CancellationToken cancellationToken)
    {
      var url = Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString(
    _options.Endpoint,
    new Dictionary<string, string?>
    {
        ["latitude"] = _options.Latitude.ToString(
            CultureInfo.InvariantCulture),
        ["longitude"] = _options.Longitude.ToString(
            CultureInfo.InvariantCulture),
        ["current"] = "temperature_2m,weather_code",
        ["timezone"] = _options.Timezone
    });
var response = await _httpClient.GetStringAsync(
    url, cancellationToken);

    using var document = JsonDocument.Parse(response);

    var current = document.RootElement.GetProperty("current");

    var temperature = current
        .GetProperty("temperature_2m").GetDouble();

    var weatherCode = current
        .GetProperty("weather_code").GetInt32();

    var (condition, description) = MapWeather(weatherCode);

    return new WeatherDto(
        _options.Location,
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
