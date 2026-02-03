using WeatherData.Application;
using WeatherData.Application.Core;
using WeatherData.Startup;

namespace WeatherData
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Setup.Configure();

            var menuManager = new MenuManager();

            var weatherApplication = new WeatherApplication(menuManager);
            weatherApplication.Start();
        }
    }
}
    