# 🌤️ Weather App - Open-Meteo

Un'applicazione console C# semplice ma completa per visualizzare le condizioni meteo in tempo reale di qualsiasi città usando l'API gratuita di Open-Meteo.

## 📋 Requisiti

- **.NET 8.0** o superiore
- **VS Code** (opzionale, ma consigliato)
- **C# DevKit** extension per VS Code

## 🚀 Come iniziare

### 1. Clona o scarica il progetto

```bash
cd Corso AI\WeatherApp\src
```

### 2. Ripristina le dipendenze

```bash
dotnet restore
```

### 3. Esegui l'app

```bash
dotnet build
dotnet run
```

## 📁 Struttura del progetto

```
WeatherApp/
├── src/
│   ├── Models/              # Entità dati
│   ├── Services/            # Logica API
│   ├── Utilities/           # Funzioni helper
│   ├── UI/                  # Interfaccia console
│   ├── Program.cs           # Entry point
│   ├── appsettings.json     # Configurazioni
│   └── WeatherApp.csproj    # File di progetto
└── README.md
```

## 🎯 Funzionalità

✅ Ricerca città per nome (supporta nomi italiani come "Napoli")  
✅ Recupero dati meteo in tempo reale da Open-Meteo  
✅ Visualizzazione condizioni attuali (temp, umidità, vento)  
✅ Previsione oraria per le prossime 24 ore  
✅ Interfaccia user-friendly con emoji  
✅ Gestione errori e input validation  

## 📡 API utilizzate

- **Open-Meteo Geocoding API**: Per convertire il nome della città in coordinate
- **Open-Meteo Forecast API**: Per recuperare i dati meteo

Entrambe le API sono **gratuite** e non richiedono autenticazione.

## ⚙️ Configurazione

Modifica `appsettings.json` per personalizzare:
- URL delle API
- Unità di misura (Celsius/Fahrenheit)
- Formato dell'orario

## 📝 Esempio di utilizzo

```
🌤️  APPLICAZIONE METEO OPEN-METEO

Inserisci il nome di una città (o 'exit' per uscire): Napoli
⏳ Caricamento dati meteo...

╔═══════════════════════════════════════════════════════╗
║ 📍 METEO A NAPOLI, Italia
╚═══════════════════════════════════════════════════════╝

┌─────────── CONDIZIONI ATTUALI ───────────┐
│ Orario:              27/03/2026 18:00
│ Condizioni:          ☀️ Cielo sereno
│ Temperatura:         18.5°C
│ Temperatura avvertita: 17.2°C
│ Umidità:             65%
│ Velocità vento:      12.3 km/h
└──────────────────────────────────────────┘
```

## 🐛 Bug risolti

### 1. **Città italiane non riconosciute**
   - **Problema**: La ricerca con "Napoli" ritornava una piccola città nel Nola (popolazione 29) anziché la capitale della Campania
   - **Causa**: L'API Open-Meteo usava `language=en` che non recognosceva i nomi italiani
   - **Soluzione**: Aggiunto supporto per `language=it` e selezione del risultato con popolazione più alta

### 2. **Errore 400 Bad Request**
   - **Problema**: L'API restituiva errore "Latitude must be in range of -90 to 90°. Given: 87618.0"
   - **Causa**: Il sistema locale italiano usa la virgola (`,`) come separatore decimale anziché il punto (`.`)
   - **Soluzione**: Uso di `CultureInfo.InvariantCulture` per formattare i numeri decimali come `40.87618` anziché `40,87618`

### 3. **Parsing JSON fallito per precipitation**
   - **Problema**: "JSON value could not be converted to System.Int32"
   - **Causa**: Il campo `precipitation` dell'API ritorna un `double` non un `int`
   - **Soluzione**: Modification del tipo da `int[]` a `double[]` nei modelli

## 🛠️ Possibili estensioni

- Database locale per salvare la cronologia
- API alternative (WeatherAPI, AccuWeather)
- Interfaccia grafica (WPF/Winforms)
- Export dati (CSV, JSON)
- Cache dei risultati

## 📄 Licenza

Libero da usare e modificare per scopo educativo.
