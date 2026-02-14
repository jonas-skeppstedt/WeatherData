using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Application.Menu;

namespace WeatherData.Application
{
    internal class WeatherApplication
    {
        public MenuManager _menuManager { get; set; }
        public WeatherApplication(MenuManager menuManager)
        {
            _menuManager = menuManager;
        }

        public async Task StartAsync()
        {
            await _menuManager.RunAsync();
        }
    }
}
