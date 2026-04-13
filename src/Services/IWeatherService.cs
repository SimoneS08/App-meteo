using WeatherApp.Models;

namespace WeatherApp.Services;

public interface IWeatherService
{
    Task<Location?> GetLocationByCityNameAsync(string cityName);
    Task<WeatherData?> GetWeatherByCityAsync(string cityName);
}
