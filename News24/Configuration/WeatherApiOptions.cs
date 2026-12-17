public class WeatherApiOptions
{
    public string BaseUrl { get; set; } = "";
    public string Endpoint { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Location { get; set; } = "";
    public string Timezone { get; set; } = "";
}