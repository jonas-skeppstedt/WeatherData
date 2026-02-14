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
        private static string FullPath(string fileName) => Path.Combine(path, fileName);

        public static async Task<List<string>> ReadFromFileAsync(string fileName)
        {
            if (!File.Exists(FullPath(fileName)))
            {
                return new List<string>()
                {
                    $"No file found on filepath: {fileName}"
                };
            }

            var fileList = new List<string>();

            using (var reader = new StreamReader(FullPath(fileName)))
            {
                string? line;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    fileList.Add(line);
                }
            }

            return fileList;
        }
        
        public static async Task WriteToFileAsync(string fileName, List<string> text)
        {
            using (var writer = new StreamWriter(FullPath(fileName)))
            {
                foreach (var row in text)
                {
                    await writer.WriteLineAsync(row);
                }
            }
        }
    }
}
