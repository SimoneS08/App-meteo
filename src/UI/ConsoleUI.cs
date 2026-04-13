using WeatherApp.Services;
using WeatherApp.Utilities;

namespace WeatherApp.UI;

public class ConsoleUI
{
    private readonly IWeatherService _weatherService;

    public ConsoleUI(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    public async Task RunAsync()
    {
        Console.WriteLine("╔════════════════════════════════════════════╗");
        Console.WriteLine("║     🌤️  APPLICAZIONE METEO OPEN-METEO       ║");
        Console.WriteLine("╚════════════════════════════════════════════╝\n");

        bool continueApp = true;

        while (continueApp)
        {
            Console.Write("Inserisci il nome di una città (o 'exit' per uscire): ");
            var cityName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(cityName))
            {
                Console.WriteLine("❌ Inserisci un nome valido.\n");
                continue;
            }

            if (cityName.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("\n👋 Arrivederci!");
                continueApp = false;
                break;
            }

            Console.WriteLine("\n⏳ Caricamento dati meteo...\n");
            var weather = await _weatherService.GetWeatherByCityAsync(cityName);

            if (weather != null)
            {
                ConsoleFormatter.DisplayWeather(weather);
            }
            else
            {
                Console.WriteLine($"❌ Impossibile recuperare i dati meteo per '{cityName}'.\n");
            }

            Console.WriteLine("\nPremi invio per continuare...");
            Console.ReadLine();
        }
    }
}
