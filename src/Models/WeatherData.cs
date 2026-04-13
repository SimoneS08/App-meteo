namespace WeatherApp.Models;

public class WeatherData
{
    public Location Location { get; set; } = new();
    public CurrentWeather Current { get; set; } = new();
    public HourlyWeather[] Hourly { get; set; } = Array.Empty<HourlyWeather>();
}

public class CurrentWeather
{
    public DateTime Time { get; set; }
    public double Temperature { get; set; }
    public double WindSpeed { get; set; }
    public int WeatherCode { get; set; }
    public int RelativeHumidity { get; set; }
    public double ApparentTemperature { get; set; }
}

public class HourlyWeather
{
    public DateTime Time { get; set; }
    public double Temperature { get; set; }
    public double Precipitation { get; set; }
}
