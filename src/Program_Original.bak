using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WeatherApp.Services;
using WeatherApp.UI;

// Carica la configurazione
var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Configura i servizi
var services = new ServiceCollection();

// HttpClient
services.AddScoped(_ => new HttpClient());

// Recupera gli URL dalla configurazione
var forecastUrl = config["ApiSettings:OpenMeteoUrl"]!;
var geocodeUrl = config["ApiSettings:GeocodeUrl"]!;

// Registra i servizi
services.AddScoped<IWeatherService>(provider =>
    new OpenMeteoWeatherService(
        provider.GetRequiredService<HttpClient>(),
        forecastUrl,
        geocodeUrl
    )
);

services.AddScoped<ConsoleUI>();

// Costruisci il service provider
var serviceProvider = services.BuildServiceProvider();

// Esegui l'app
var ui = serviceProvider.GetRequiredService<ConsoleUI>();
await ui.RunAsync();
