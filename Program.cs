using WeatherData.Application;
using WeatherData.Application.Core;
using WeatherData.Startup;

namespace WeatherData
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var weatherApplication = await Setup.Configure();
            await weatherApplication.Start();
        }
    }
}
    