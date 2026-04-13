using System.Globalization;
using System.Text.Json;
using WeatherApp.Models;

namespace WeatherApp.Services;

/// <summary>
/// Servizio per ottenere dati meteorologici utilizzando l'API Open-Meteo.
/// Implementa l'interfaccia IWeatherService per fornire funzionalità di geolocalizzazione e previsioni del tempo.
/// </summary>
public class OpenMeteoWeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly string _forecastUrl;
    private readonly string _geocodeUrl;

    /// <summary>
    /// Inizializza una nuova istanza del servizio OpenMeteoWeatherService.
    /// </summary>
    /// <param name="httpClient">Il client HTTP utilizzato per le richieste API.</param>
    /// <param name="forecastUrl">L'URL base per le previsioni del tempo.</param>
    /// <param name="geocodeUrl">L'URL base per la geolocalizzazione.</param>
    public OpenMeteoWeatherService(HttpClient httpClient, string forecastUrl, string geocodeUrl)
    {
        _httpClient = httpClient;
        _forecastUrl = forecastUrl;
        _geocodeUrl = geocodeUrl;
    }

    /// <summary>
    /// Ottiene la posizione geografica di una città tramite il suo nome utilizzando l'API di geolocalizzazione.
    /// </summary>
    /// <param name="cityName">Il nome della città da cercare.</param>
    /// <returns>Un oggetto Location se trovato, altrimenti null.</returns>
    public async Task<Location?> GetLocationByCityNameAsync(string cityName)
    {
        try
        {
            // Prova prima con lingua italiana, poi inglese
            var url = $"{_geocodeUrl}?name={Uri.EscapeDataString(cityName)}&count=5&language=it&format=json";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<GeocodeResponse>(json, options);

            if (result?.Results?.Length > 0)
            {
                // Cerca la capitale (feature_code = PPLA) o il primo risultato con popolazione significativa
                var best = result.Results.OrderByDescending(r => r.Population).FirstOrDefault();
                
                if (best != null)
                {
                    return new Location
                    {
                        Name = best.Name,
                        Country = best.Country,
                        Latitude = best.Latitude,
                        Longitude = best.Longitude
                    };
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Errore nel recupero della geolocalizzazione: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Ottiene i dati meteorologici correnti e orari per una città specificata.
    /// </summary>
    /// <param name="cityName">Il nome della città per cui ottenere i dati meteo.</param>
    /// <returns>Un oggetto WeatherData con le informazioni meteorologiche, oppure null se non trovato.</returns>
    public async Task<WeatherData?> GetWeatherByCityAsync(string cityName)
    {
        try
        {
            // Cerca le coordinate geografiche della città tramite il nome
            var location = await GetLocationByCityNameAsync(cityName);
            
            // Se la città non viene trovata, interrompe l'esecuzione
            if (location == null)
            {
                Console.WriteLine($"Città '{cityName}' non trovata.");
                return null;
            }
        
            // Costruisce l'URL per la richiesta alle API meteo
            // Include dati attuali, previsioni orarie per 4 giorni,
            // unità di misura in Celsius e km/h, e timezone automatica
            var url = $"{_forecastUrl}?latitude={location.Latitude.ToString(CultureInfo.InvariantCulture)}&longitude={location.Longitude.ToString(CultureInfo.InvariantCulture)}" +
                      "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,wind_speed_10m" +
                      "&hourly=temperature_2m,precipitation" +
                      "&forecast_days=4" +
                      "&temperature_unit=celsius" +
                      "&wind_speed_unit=kmh" +
                      "&timezone=auto";

            // Esegue la chiamata HTTP verso il servizio meteo
            var response = await _httpClient.GetAsync(url);

            // Lancia un'eccezione se la risposta HTTP non è valida (es. 404, 500, ecc.)
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            // Configura il deserializzatore per ignorare maiuscole/minuscole nei nomi delle proprietà
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            // Converte il JSON ricevuto in un oggetto ForecastResponse
            var forecast = JsonSerializer.Deserialize<ForecastResponse>(json, options);

            if (forecast?.Current == null)
                return null;

            var weatherData = new WeatherData
            {
                Location = location,
                Current = new CurrentWeather
                {
                    Time = forecast.Current.Time,
                    Temperature = forecast.Current.Temperature2m,
                    RelativeHumidity = forecast.Current.RelativeHumidity2m,
                    ApparentTemperature = forecast.Current.ApparentTemperature,
                    WeatherCode = forecast.Current.WeatherCode,
                    WindSpeed = forecast.Current.WindSpeed10m
                }
            };

            // Aggiungi i dati orari se disponibili
            if (forecast.Hourly?.Time?.Length > 0)
            {
                var hourlyList = new List<HourlyWeather>();
                for (int i = 0; i < Math.Min(96, forecast.Hourly.Time.Length); i++)
                {
                    hourlyList.Add(new HourlyWeather
                    {
                        Time = forecast.Hourly.Time[i],
                        Temperature = forecast.Hourly.Temperature2m?[i] ?? 0,
                        Precipitation = forecast.Hourly.Precipitation?[i] ?? 0
                    });
                }
                weatherData.Hourly = hourlyList.ToArray();
            }

            return weatherData;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Errore nel recupero dei dati meteo: {ex.Message}");
            return null;
        }
    }
}
