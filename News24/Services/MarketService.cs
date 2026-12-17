using System.Text.Json;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.WebUtilities;

public class MarketService
{
    private readonly HttpClient _httpClient;
    private readonly MarketApiOptions _options;

    public MarketService(
        HttpClient httpClient,
        IOptions<MarketApiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<MarketIndexDto> GetMarketIndexAsync(
        CancellationToken cancellationToken)
    {
        var url = QueryHelpers.AddQueryString(
            _options.Endpoint,
            new Dictionary<string, string?>
            {
                ["region"] = _options.Region,
                ["code"] = _options.Symbol
            });

        var response = await _httpClient.GetStringAsync(
            url, cancellationToken);

        using var document = JsonDocument.Parse(response);

        var root = document.RootElement;

        if (root.GetProperty("code").GetInt32() != 0)
        {
            throw new InvalidOperationException(
                "Unable to retrieve market data.");
        }

        var data = root.GetProperty("data");

        return new MarketIndexDto(
            _options.Name,
            data.GetProperty("s").GetString()!,
            data.GetProperty("ld").GetDecimal(),
            data.GetProperty("ch").GetDecimal(),
            data.GetProperty("chp").GetDecimal(),
            data.GetProperty("o").GetDecimal(),
            data.GetProperty("p").GetDecimal(),
            data.GetProperty("h").GetDecimal(),
            data.GetProperty("l").GetDecimal(),
            DateTimeOffset.FromUnixTimeMilliseconds(
                data.GetProperty("t").GetInt64())
        );
    }
}