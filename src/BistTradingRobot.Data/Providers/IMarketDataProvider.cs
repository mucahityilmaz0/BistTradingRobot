using BistTradingRobot.Core.Models;

namespace BistTradingRobot.Data.Providers;

public interface IMarketDataProvider
{
    Task<List<StockPrice>> GetMarketDataAsync(
        string symbol,
        DateTime startDate,
        DateTime endDate);
}