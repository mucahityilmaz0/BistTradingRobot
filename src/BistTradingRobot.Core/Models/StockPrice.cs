
namespace BistTradingRobot.Core.Models;

public class StockPrice
{
    public long Id { get; set; }

    public string Symbol { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public decimal Open { get; set; }

    public decimal High { get; set; }

    public decimal Low { get; set; }

    public decimal Close { get; set; }

    public decimal Volume { get; set; }

    public bool IsAdjusted { get; set; }

    public string Source { get; set; } = string.Empty;
}
