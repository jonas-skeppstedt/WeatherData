using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application;
using WeatherData.Application.Core;
using WeatherData.Application.Menu;
using WeatherData.Application.Services;

namespace WeatherData.Startup
{
    internal class Setup
    {
        public static WeatherApplication Configure()
        {
            ConfigureConsole();

            var menuManager = new MenuManager();

            var weatherDataService = new WeatherDataService();
            var temporaryService = new TemporaryService(menuManager, weatherDataService);

            var mainMenu = new MainMenu(menuManager);
            var insideMenu = new InsideMenu(menuManager, weatherDataService, temporaryService);
            var outsideMenu = new OutsideMenu(menuManager, weatherDataService, temporaryService);
            var readOrWriteMenu = new ReadOrWriteMenu(menuManager);
            var overviewMenu = new OverviewMenu(menuManager, weatherDataService, temporaryService);
            var exitMenu = new ExitMenu(menuManager);

            menuManager.SetMenu(mainMenu);
            menuManager.SetMenu(insideMenu);
            menuManager.SetMenu(outsideMenu);
            menuManager.SetMenu(readOrWriteMenu);
            menuManager.SetMenu(overviewMenu);
            menuManager.SetMenu(exitMenu);

            var weatherApplication = new WeatherApplication(menuManager);
            return weatherApplication;
        }

        private static void ConfigureConsole()
        {
            Console.CursorVisible = false;
        }
    }
}
