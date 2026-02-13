using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Helpers;

namespace WeatherData.Application.Services
{
    internal class FileService
    {
        // Read file

        public List<string> ReadFromFile(string filePath)
        {
            return FileReader.ReadFromFile(filePath);
        }


        // Write file
        public void WriteToFile(string filePath, List<string> list)
        {
            FileReader.WriteToFile(filePath, list);
        }

    }
}
