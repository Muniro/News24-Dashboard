using News24.Data;
using News24.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpClient<WeatherService>();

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

app.UseHttpsRedirection();



app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
