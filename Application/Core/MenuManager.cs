using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Interfaces;
using WeatherData.Enums;

namespace WeatherData.Application.Core
{
    internal class MenuManager
    {
        private Dictionary<MenuType, IMenu> _menus = new Dictionary<MenuType, IMenu>();

        public void SetMenu(IMenu menu)
        {
            _menus.Add(menu.Type, menu);
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("Hej");

                var menuState = _menus[MenuType.MainMenu].Show();

                switch (menuState)
                {
                    case MenuState.None: continue;
                    case MenuState.Back: _menus.Clear(); break;
                    case MenuState.Quit: Environment.Exit(0); break;
                }

                Console.ReadKey(true);
            }
        }
    }
}
