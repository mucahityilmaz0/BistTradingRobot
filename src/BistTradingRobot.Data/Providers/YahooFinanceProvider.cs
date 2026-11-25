using BistTradingRobot.Core.Models;
using System.Text.Json;

namespace BistTradingRobot.Data.Providers;

public class YahooFinanceProvider : IMarketDataProvider
{
    // HttpClient alanı
    private readonly HttpClient _httpClient;

    // Constructor
    public YahooFinanceProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Interface metodu
    public async Task<List<StockPrice>> GetMarketDataAsync(
        string symbol,
        DateTime startDate,
        DateTime endDate)
    {
        long period1 = new DateTimeOffset(startDate.Date).ToUnixTimeSeconds();

        long period2 = new DateTimeOffset(
            endDate.Date.AddDays(1)
        ).ToUnixTimeSeconds();
        string yahooSymbol = symbol + ".IS";
        string url = $"https://query1.finance.yahoo.com/v8/finance/chart/{yahooSymbol}?period1={period1}&period2={period2}&interval=1d";
        HttpResponseMessage response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        
        string json = await response.Content.ReadAsStringAsync();

        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement root = document.RootElement;
        JsonElement chart = root.GetProperty("chart");
        JsonElement result = chart.GetProperty("result");
        JsonElement firstResult = result[0];
        JsonElement timestamps = firstResult.GetProperty("timestamp");
        JsonElement indicators = firstResult.GetProperty("indicators");
        JsonElement quote = indicators.GetProperty("quote");
        JsonElement priceData = quote[0];
        JsonElement opens = priceData.GetProperty("open");
        JsonElement highs = priceData.GetProperty("high");
        JsonElement lows = priceData.GetProperty("low");
        JsonElement closes = priceData.GetProperty("close");
        JsonElement volumes = priceData.GetProperty("volume");

        List<StockPrice> stockPrices = new();
        int count = timestamps.GetArrayLength();

for (int i = 0; i < count; i++)
{
    // Eksik fiyat veya hacim verisi varsa bu günü atla.
    if (opens[i].ValueKind == JsonValueKind.Null ||
        highs[i].ValueKind == JsonValueKind.Null ||
        lows[i].ValueKind == JsonValueKind.Null ||
        closes[i].ValueKind == JsonValueKind.Null ||
        volumes[i].ValueKind == JsonValueKind.Null)
    {
        continue;
    }

    // Unix timestamp değerini Türkiye tarihine dönüştür.
    long timestamp = timestamps[i].GetInt64();

    DateTime date = DateTimeOffset
        .FromUnixTimeSeconds(timestamp)
        .ToOffset(TimeSpan.FromHours(3))
        .DateTime;

    // Günlük fiyat ve hacim bilgilerini oku.
    decimal open = opens[i].GetDecimal();
    decimal high = highs[i].GetDecimal();
    decimal low = lows[i].GetDecimal();
    decimal close = closes[i].GetDecimal();
    decimal volume = volumes[i].GetDecimal();

    // StockPrice nesnesini oluştur.
    StockPrice stockPrice = new()
    {
        Symbol = symbol,
        Date = date,
        Open = open,
        High = high,
        Low = low,
        Close = close,
        Volume = volume,
        IsAdjusted = false,
        Source = "YahooFinance"
    };

    // Oluşturulan nesneyi listeye ekle.
    stockPrices.Add(stockPrice);
}

return stockPrices;
    }
}