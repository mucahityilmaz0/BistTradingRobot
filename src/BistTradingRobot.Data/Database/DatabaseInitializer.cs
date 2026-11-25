using Microsoft.EntityFrameworkCore;

namespace BistTradingRobot.Data.Database;
public class DatabaseInitializer
{
    public static async Task InitializeAsync(TradingDbContext context)
    {
        await context.Database.EnsureCreatedAsync();
    }
}