namespace BistTradingRobot.Analysis.Indicators
{
    public class CrossoverDetector
    {
        public static CrossoverResult? Detect(
            List<decimal?> series1,
            List<decimal?> series2,
            List<DateTime> dates)
        {
            if (series1.Count != series2.Count || 
                series1.Count != dates.Count || 
                series1.Count < 2 ||
                series2.Count < 2)
                throw new ArgumentException("Series must have the same length.");

            CrossoverResult? lastCrossover = null;
            for (int i = 1; i < series1.Count; i++)
            {
                if(series1[i-1]== null || series2[i-1]==null
                    || series1[i]==null || series2[i]==null)
                {
                    continue;
                }
                if (series1[i - 1] < series2[i - 1] &&
                    ( series1[i] > series2[i]))
                {
                    lastCrossover = new CrossoverResult
                {
                    Type = CrossoverType.GoldenCross,
                    Date = dates[i],
                    Series1Value = series1[i].Value,
                    Series2Value = series2[i].Value
                };
                }
                else if (series1[i - 1] > series2[i - 1] &&
                         (series1[i ] < series2[i ] ))
                {
                    lastCrossover = new CrossoverResult
                {
                    Type = CrossoverType.DeathCross,
                    Date = dates[i],
                    Series1Value = series1[i].Value,
                    Series2Value = series2[i].Value
                };
                }
            }

            return lastCrossover;
        }
    }
}