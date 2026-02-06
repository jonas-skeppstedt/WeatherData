using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherData.Helpers
{
    internal static class FileReader
    {
        public static List<string> ReadLines(string filePath)
        {
            if (File.Exists(filePath))
            {
                return File.ReadAllLines(filePath).ToList();
            }

            throw new Exception($"No file found on filepath");
        }
    }
}
