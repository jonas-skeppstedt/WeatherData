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

        public void Start()
        {
            var mainMenu = new MainMenu();
            _menuManager.SetMenu(mainMenu);

            _menuManager.Run();
        }
    }
}
