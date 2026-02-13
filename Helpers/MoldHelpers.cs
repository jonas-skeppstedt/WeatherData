using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherData.Helpers
{
    internal static class MoldHelpers
    {
        public static double MoldRisk(double temperatureC, double relativeHumidity)
        {
            int minHumidity = 75;
            int minTemp = 0;
            int maxTemp = 50;

            if (relativeHumidity < minHumidity || temperatureC < minTemp || temperatureC > maxTemp)
                return 0;

            double h = Math.Clamp((relativeHumidity - minHumidity) / 25.0, 0.0, 1.0);
            double t = Math.Clamp(temperatureC / maxTemp, 0.0, 1.0);

            double risk = h * t * 100.0;

            return risk;
        }

        public static List<string> MoldAlgorithmAsString()
        {
            return new List<string>
            {
               "=== MOLD RISK ALGORITHM ===",
                "",
                "risk = h * t * 100, where:",
                "  h = Clamp((relative humidity - 75) / 25, 0, 1)",
                "  t = Clamp(temperature / 50, 0, 1)",
                "",
                "Conditions: min relative humidity 75%, temperature 0–50°C.",
                "If relative humidity < 75% or temperature outside range: risk = 0."
            };
        }
    }
}
