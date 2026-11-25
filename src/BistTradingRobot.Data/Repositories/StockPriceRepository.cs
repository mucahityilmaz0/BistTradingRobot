using BistTradingRobot.Data.Database;
using BistTradingRobot.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BistTradingRobot.Data.Repositories;

public class StockPriceRepository
{
    private readonly TradingDbContext _context;

    public StockPriceRepository(TradingDbContext context)
    {
        _context = context;
    }

    // Yeni hisse fiyatı kaydetme
   public async Task<bool> AddAsync(StockPrice stockPrice)
{
    bool exists = await _context.StockPrices
        .AnyAsync(x =>
            x.Symbol == stockPrice.Symbol &&
            x.Date == stockPrice.Date &&
            x.IsAdjusted == stockPrice.IsAdjusted &&
            x.Source == stockPrice.Source);

    if (exists)
    {
        return false;
    }

    await _context.StockPrices.AddAsync(stockPrice);
    await _context.SaveChangesAsync();

    return true;
}

public async Task<int> AddRangeAsync(List<StockPrice> stockPrices)
    {
        int addedCount = 0;

        foreach (var stockPrice in stockPrices)
        {
            bool exists = await _context.StockPrices
        .AnyAsync(x =>
            x.Symbol == stockPrice.Symbol &&
            x.Date == stockPrice.Date &&
            x.IsAdjusted == stockPrice.IsAdjusted &&
            x.Source == stockPrice.Source);

            if (!exists)
            {
                await _context.StockPrices.AddAsync(stockPrice);
                addedCount++;
            }
        }
       await _context.SaveChangesAsync();
        return addedCount;
    }

    // Hisse sembolüne göre fiyatları getirme
   public async Task<List<StockPrice>> GetBySymbolAsync(string symbol)
{
    return await _context.StockPrices
        .Where(x => x.Symbol == symbol)
        .OrderBy(x => x.Date)
        .ToListAsync();
}
    public async Task<List<StockPrice>> GetByDateRangeAsync(
    string symbol,
    DateTime startDate,
    DateTime endDate)
{
    return await _context.StockPrices
        .Where(x => x.Symbol == symbol &&
                    x.Date >= startDate &&
                    x.Date <= endDate)
        .OrderBy(x => x.Date)
        .ToListAsync();
}
}