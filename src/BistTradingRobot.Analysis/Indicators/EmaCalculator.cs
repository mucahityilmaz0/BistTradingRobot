using System;
using System.Linq;
using System.Collections.Generic;

namespace BistTradingRobot.Analysis.Indicators;

public class EmaCalculator
{
    public List<decimal?> CalculateEma(List<decimal> prices, int period)
    {
        if (prices == null)
             throw new ArgumentNullException(nameof(prices));

        if (period <= 0)
            throw new ArgumentException("Period must be greater than zero.");

        if (prices.Count < period)
            throw new ArgumentException("Insufficient price data.");

        var emaValues = new List<decimal?>();

        for (int i = 0; i < period - 1; i++)
        {
            emaValues.Add(null); // Not enough data to calculate EMA
        }
        decimal multiplier = 2m / (period + 1);

        // Calculate the initial SMA (Simple Moving Average) for the first 'period' values
        decimal sma = prices.Take(period).Average();
        emaValues.Add(sma);

        // Calculate EMA for the rest of the prices
        for (int i = period; i < prices.Count; i++)
        {
            decimal previousEma = emaValues.Last() ?? throw new InvalidOperationException("Previous EMA cannot be null.");
            decimal ema = ((prices[i] - previousEma) * multiplier) + previousEma;
            emaValues.Add(ema);
        }

        return emaValues;
        
    }
}