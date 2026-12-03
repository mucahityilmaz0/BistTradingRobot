using System.IO;
using Microsoft.EntityFrameworkCore;
using BistTradingRobot.Data.Database;
using BistTradingRobot.Core.Models;
using BistTradingRobot.Data.Repositories;
using BistTradingRobot.Data.Providers;
using BistTradingRobot.Analysis.Indicators;



// 1. Data klasörünün yolunu belirle
string projectDirectory = Directory.GetCurrentDirectory();

string dataDirectory = Path.Combine(projectDirectory, "data");

// 2. Klasör yoksa oluştur
Directory.CreateDirectory(dataDirectory);

// 3. Veritabanı dosyasının yolunu belirle
string databasePath = Path.Combine(dataDirectory, "bist-trading.db");

// 4. SQLite bağlantısını yapılandır
var options = new DbContextOptionsBuilder<TradingDbContext>()
    .UseSqlite($"Data Source={databasePath}")
    .Options;

// 5. DbContext oluştur ve veritabanını başlat
await using var context = new TradingDbContext(options);

await DatabaseInitializer.InitializeAsync(context);

Console.WriteLine("Database initialized successfully!");
Console.WriteLine($"Database location: {databasePath}");

var tables = await context.Database
    .GetPendingMigrationsAsync();

Console.WriteLine($"Pending migrations: {tables.Count()}");

var connection = context.Database.GetDbConnection();

await connection.OpenAsync();

await using var command = connection.CreateCommand();

command.CommandText = @"
    SELECT name
    FROM sqlite_master
    WHERE type = 'table';
";

await using var reader = await command.ExecuteReaderAsync();

while (await reader.ReadAsync())
{
    Console.WriteLine($"Table: {reader.GetString(0)}");
}

// Repository oluştur
var repository = new StockPriceRepository(context);

var pricesInRange = await repository.GetByDateRangeAsync(
    "BFREN",
    new DateTime(2026, 11, 17),
    new DateTime(2026, 11, 19)
);





// BFREN kayıtlarını getir
var prices = await repository.GetBySymbolAsync("BFREN");

var orderedPrices = prices
    .OrderBy(x => x.Date)
    .ToList();

var closingPrices = orderedPrices
    .Select(x => x.Close)
    .ToList();
var dates = orderedPrices
    .Select(x => x.Date)
    .ToList();

Console.WriteLine($"Total closing prices: {closingPrices.Count}");
// Calculate EMA
var emaCalculator = new EmaCalculator();
var ema9 = emaCalculator.CalculateEma(closingPrices, 9);
var ema14 = emaCalculator.CalculateEma(closingPrices, 14);

var crossovers = CrossoverDetector.Detect(
    ema9, ema14, dates, "EMA 9", "EMA 14");

if (crossovers.Count > 0)
{
    foreach (var crossover in crossovers)
    {
        Console.WriteLine($"Crossover Type: {crossover.Type}");
        Console.WriteLine($"Crossover Date: {crossover.Date:dd.MM.yyyy}");
        Console.WriteLine($"Series 1: {crossover.Series1Name}");
        Console.WriteLine($"Series 2: {crossover.Series2Name}");
        Console.WriteLine($"Series 1 Value: {crossover.Series1Value:F2}");
        Console.WriteLine($"Series 2 Value: {crossover.Series2Value:F2}");
        Console.WriteLine("--------------------------------");
    }
}
else
{
    Console.WriteLine("No crossovers detected.");
}

for (int i = 0; i < orderedPrices.Count; i++)
{
    Console.WriteLine(
        $"Date: {orderedPrices[i].Date:dd.MM.yyyy} | " +
        $"Close: {closingPrices[i]} | " +
        $"EMA 9: {ema9[i]?.ToString("F2") ?? "-"} | " +
        $"EMA 14: {ema14[i]?.ToString("F2") ?? "-"}"
    );
}

// Kayıtları ekrana yazdır
/*foreach (var price in prices)
{
    Console.WriteLine(
        $"Symbol: {price.Symbol} | " +
        $"Date: {price.Date:dd.MM.yyyy} | " +
        $"Open: {price.Open} | " +
        $"High: {price.High} | " +
        $"Low: {price.Low} | " +
        $"Close: {price.Close} | " +
        $"Volume: {price.Volume}");
}

foreach (var price in pricesInRange)
{
    Console.WriteLine(
        $"Symbol: {price.Symbol} | Date: {price.Date:dd.MM.yyyy} | Close: {price.Close}"
    );
}*/

using var httpClient = new HttpClient();

httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/58.0.3029.110 Safari/537.3"
);  

YahooFinanceProvider provider = new YahooFinanceProvider(httpClient);

List<StockPrice> marketPrices = await provider.GetMarketDataAsync(
    "BFREN",
    new DateTime(2026, 11, 1),
    new DateTime(2026, 11, 24) 
);

Console.WriteLine($"Retrieved {marketPrices.Count} market prices for BFREN from Yahoo Finance.");   

int addedCount = await repository.AddRangeAsync(marketPrices);
Console.WriteLine($"Added {addedCount} market prices to the database.");

