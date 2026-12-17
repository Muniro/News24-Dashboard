using News24.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpClient<IWeatherService, WeatherService>();


builder.Services.Configure<WeatherApiOptions>(
    builder.Configuration.GetSection("WeatherApi"));

builder.Services.AddHttpClient<WeatherService>(
    (provider, client) =>
    {
        var options = provider
            .GetRequiredService<IOptions<WeatherApiOptions>>()
            .Value;

        client.BaseAddress = new Uri(options.BaseUrl);
    });

    builder.Services.Configure<MarketApiOptions>(
    builder.Configuration.GetSection("MarketApi"));

builder.Services.AddHttpClient<MarketService>(
    (provider, client) =>
    {
        var options = provider
            .GetRequiredService<IOptions<MarketApiOptions>>()
            .Value;

        client.BaseAddress = new Uri(options.BaseUrl);

        client.DefaultRequestHeaders.Add(
            "token", options.Token);
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactDashboard", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseCors("ReactDashboard");

app.MapGet("/api/weather",
    async (WeatherService service,
           CancellationToken cancellationToken) =>
    {
        var weather = await service.GetWeatherAsync(
            cancellationToken);

        return Results.Ok(weather);
    });

    app.MapGet("/api/market/ftse100",
    async (MarketService service,
           CancellationToken cancellationToken) =>
    {
        var market = await service.GetMarketIndexAsync(
            cancellationToken);

        return Results.Ok(market);
    });


app.UseHttpsRedirection();



app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
