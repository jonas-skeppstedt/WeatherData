using WeatherData.Application;
using WeatherData.Application.Core;
using WeatherData.Startup;

namespace WeatherData
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var weatherApplication = Setup.Configure();
            weatherApplication.Start();
        }
    }
}
    