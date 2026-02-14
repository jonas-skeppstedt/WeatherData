using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application;
using WeatherData.Application.Core;
using WeatherData.Application.Menu;
using WeatherData.Application.Presentation;
using WeatherData.Application.Services;

namespace WeatherData.Startup
{
    internal class Setup
    {
        public static async Task<WeatherApplication> ConfigureAsync()
        {
            ConfigureConsole();

            var renderer = new Renderer();

            var menuManager = new MenuManager(renderer);

            var weatherDataService = await WeatherDataService.CreateAsync();
            var menuService = new MenuService(weatherDataService);

            var mainMenu = new MainMenu(menuManager);
            var insideMenu = new InsideMenu(menuManager, menuService);
            var outsideMenu = new OutsideMenu(menuManager, menuService);
            var readOrWriteMenu = new ReadOrWriteMenu(menuManager);
            var overviewMenu = new OverviewMenu(menuManager, menuService);
            var exitMenu = new ExitMenu(menuManager);

            menuManager.SetMenu(mainMenu);
            menuManager.SetMenu(insideMenu);
            menuManager.SetMenu(outsideMenu);
            menuManager.SetMenu(readOrWriteMenu);
            menuManager.SetMenu(overviewMenu);
            menuManager.SetMenu(exitMenu);

            return new WeatherApplication(menuManager);
        }

        private static void ConfigureConsole()
        {
            Console.CursorVisible = false;
        }
    }
}
