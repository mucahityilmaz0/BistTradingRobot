namespace BistTradingRobot.Analysis.Indicators
{
    public class CrossoverDetector
    {
        public static List<CrossoverResult> Detect(
            List<decimal?> series1,
            List<decimal?> series2,
            List<DateTime> dates,
            string series1Name,
            string series2Name)
        {
            var crossovers = new List<CrossoverResult>();
            if (series1.Count != series2.Count || 
                series1.Count != dates.Count || 
                series1.Count < 2 ||
                series2.Count < 2)
                throw new ArgumentException("Series must have the same length.");

            for (int i = 1; i < series1.Count; i++)
            {
                if (series1[i - 1] is not decimal previousSeries1Value ||
                    series2[i - 1] is not decimal previousSeries2Value ||
                    series1[i] is not decimal currentSeries1Value ||
                    series2[i] is not decimal currentSeries2Value)
                {
                    continue;
                }
                if (previousSeries1Value < previousSeries2Value &&
                    currentSeries1Value > currentSeries2Value)
                {
                    crossovers.Add(new CrossoverResult
                {
                    Type = CrossoverType.GoldenCross,
                    Date = dates[i],
                    Series1Name = series1Name,
                    Series2Name = series2Name,
                    Series1Value = currentSeries1Value,
                    Series2Value = currentSeries2Value
                });
                }
                else if (previousSeries1Value > previousSeries2Value &&
                         currentSeries1Value < currentSeries2Value)
                {
                    crossovers.Add(new CrossoverResult
                {
                    Type = CrossoverType.DeathCross,
                    Date = dates[i],
                    Series1Name = series1Name,
                    Series2Name = series2Name,
                    Series1Value = currentSeries1Value,
                    Series2Value = currentSeries2Value
                });
                }
            }

            return crossovers;
        }
    }
}