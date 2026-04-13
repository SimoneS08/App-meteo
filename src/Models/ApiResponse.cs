using System.Text.Json.Serialization;

namespace WeatherApp.Models;

public class GeocodeResponse
{
    public GeocodeResult[]? Results { get; set; }
}

public class GeocodeResult
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string Country { get; set; } = string.Empty;
    public string Admin1 { get; set; } = string.Empty;
    public int Population { get; set; }
}

public class ForecastResponse
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public Current? Current { get; set; }
    public Hourly? Hourly { get; set; }
}

public class Current
{
    public DateTime Time { get; set; }
    public int Interval { get; set; }
    
    [JsonPropertyName("temperature_2m")]
    public double Temperature2m { get; set; }
    
    [JsonPropertyName("relative_humidity_2m")]
    public int RelativeHumidity2m { get; set; }
    
    [JsonPropertyName("apparent_temperature")]
    public double ApparentTemperature { get; set; }
    
    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }
    
    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed10m { get; set; }
}

public class Hourly
{
    public DateTime[]? Time { get; set; }
    
    [JsonPropertyName("temperature_2m")]
    public double[]? Temperature2m { get; set; }
    
    public double[]? Precipitation { get; set; }
}
