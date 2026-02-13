using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherData.Helpers
{
    internal static class FileHelper
    {
        private static string path = "../../../Resources/";

        public static List<string> ReadFromFile(string fileName)
        {
            var fullPath = Path.Combine(path, fileName);
            if (!File.Exists(fullPath))
            {
                return new List<string>()
                {
                    $"No file found on filepath: {fileName}"
                };
            }

            var fileList = new List<string>();
            using (var reader = new StreamReader(fullPath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    fileList.Add(line);
                }
            }
            return fileList;
        }

        
        public static void WriteToFile(string fileName, List<string> text)
        {
            var fullPath = Path.Combine(path, fileName);
            using (StreamWriter streamWriter = new StreamWriter(fullPath))
            {
                foreach (var row in text)
                {
                    streamWriter.WriteLine(row);
                }
            }
        }
    }
}
