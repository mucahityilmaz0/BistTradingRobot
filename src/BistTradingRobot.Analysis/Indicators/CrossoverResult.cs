namespace BistTradingRobot.Analysis.Indicators;

public class CrossoverResult
{
    public CrossoverType Type { get; set; }

    public DateTime Date { get; set; }

    public decimal Series1Value { get; set; }

    public decimal Series2Value { get; set; }

    public string Series1Name { get; set; } = string.Empty; 
    public string Series2Name { get; set; } = string.Empty;
}