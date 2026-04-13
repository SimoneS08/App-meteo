using WeatherApp.Models;

namespace WeatherApp.Utilities;

public static class ConsoleFormatter
{
    private static readonly Dictionary<int, string> WeatherCodeDescriptions = new()
    {
        { 0, "☀️ Cielo sereno" },
        { 1, "🌤️  Prevalentemente sereno" },
        { 2, "⛅ Parzialmente nuvoloso" },
        { 3, "☁️ Nuvoloso" },
        { 45, "🌫️  Nebbia" },
        { 48, "🌫️  Nebbia gelata" },
        { 51, "🌧️  Pioggia leggera" },
        { 53, "🌧️  Pioggia" },
        { 55, "🌧️  Pioggia intensa" },
        { 61, "🌧️  Pioggia" },
        { 63, "🌧️  Pioggia moderata" },
        { 65, "⛈️  Pioggia intensa" },
        { 71, "❄️ Neve leggera" },
        { 73, "❄️ Neve" },
        { 75, "❄️ Neve intensa" },
        { 80, "🌧️  Pioggia in rovesci" },
        { 81, "🌧️  Pioggia moderata in rovesci" },
        { 82, "⛈️  Pioggia intensa in rovesci" },
        { 85, "❄️ Neve in rovesci" },
        { 86, "❄️ Neve intensa in rovesci" },
        { 95, "⛈️  Temporale" },
        { 96, "⛈️  Temporale con grandine leggera" },
        { 99, "⛈️  Temporale con grandine" }
    };

    public static void DisplayWeather(WeatherData weather)
    {
        string headerText = $"📍 METEO A {weather.Location.Name.ToUpper()}, {weather.Location.Country}";
        int boxWidth = 49;
        string centeredHeader = headerText.PadLeft((boxWidth + headerText.Length) / 2).PadRight(boxWidth);
        Console.WriteLine("╔═════════════════════════════════════════════════╗");
        Console.WriteLine($"║{centeredHeader}║");
        Console.WriteLine("╚═════════════════════════════════════════════════╝\n");

        var current = weather.Current;
        var description = GetWeatherDescription(current.WeatherCode);

        Console.WriteLine("┌─────────── CONDIZIONI ATTUALI ───────────┐");
        Console.WriteLine($"│ Orario:              📅 {current.Time:dd/MM/yyyy HH:mm}");
        Console.WriteLine($"│ Condizioni:          {description}");
        Console.WriteLine($"│ Temperatura:         🌡️ {current.Temperature:F1}°C");
        Console.WriteLine($"│ Temperatura avvertita: 🌡️ {current.ApparentTemperature:F1}°C");
        Console.WriteLine($"│ Umidità:            🌧️ {current.RelativeHumidity}%");
        Console.WriteLine($"│ Velocità vento:      🌬️  {current.WindSpeed:F1} km/h");
        Console.WriteLine("└──────────────────────────────────────────┘\n");

        if (weather.Hourly.Length > 0)
        {
            DisplayHourlyForecast(weather.Hourly, weather.Current.Time);
        }
    }

    private static void DisplayHourlyForecast(HourlyWeather[] hourly, DateTime currentTime)
    {
        Console.WriteLine("┌───────────── PREVISIONE PROSSIME 96 ORE ─────────────┐");
        Console.WriteLine("│ Data Ora    │ Temp  │ Pioggia│");
        Console.WriteLine("├─────────────┼───────┼────────┤");

        int startIndex = Array.FindIndex(hourly, h => h.Time >= currentTime);
        if (startIndex == -1) startIndex = 0;

        for (int i = startIndex; i < Math.Min(startIndex + 96, hourly.Length); i += 6)
        {
            var h = hourly[i];
            Console.WriteLine($"│ {h.Time:dd/MM HH:mm} │ {h.Temperature:F1}°C │ {h.Precipitation}mm │");
        }

        Console.WriteLine("└─────────────────────────────────────────────────────┘");
    }

    public static string GetWeatherDescription(int code)
    {
        return WeatherCodeDescriptions.TryGetValue(code, out var description) 
            ? description 
            : $"Codice meteo: {code}";
    }
}
