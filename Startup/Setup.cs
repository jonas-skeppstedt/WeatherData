using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application;
using WeatherData.Application.Core;
using WeatherData.Application.Menu;

namespace WeatherData.Startup
{
    internal class Setup
    {
        public static WeatherApplication Configure()
        {
            
            ConfigureConsole();
            var menuManager = new MenuManager();
            var mainMenu = new MainMenu(menuManager);
            var insideMenu = new InsideMenu(menuManager);
            var outsideMenu = new OutsideMenu(menuManager);
            menuManager.SetMenu(mainMenu);
            menuManager.SetMenu(insideMenu);
            menuManager.SetMenu(outsideMenu);
            var weatherApplication = new WeatherApplication(menuManager);
            return weatherApplication;

        }

        private static void ConfigureConsole()
        {
            Console.CursorVisible = false;
        }



    }
}
