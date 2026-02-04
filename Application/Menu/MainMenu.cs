using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Enums;

namespace WeatherData.Application.Menu
{
    internal class MainMenu : MenuBase
    {
        public MainMenu(MenuManager menuManager) : base(menuManager)
        {
        }

        public override MenuType Type => MenuType.MainMenu;

        public override MenuState Show()
        {
            Console.WriteLine("Inne i menyn");

            

            ConsoleKeyInfo key = Console.ReadKey(true);


            switch(key.Key)
            {
                case ConsoleKey.I:
                    return _menuManager.NavigateTo(MenuType.InsideMenu);
                case ConsoleKey.O:
                    return _menuManager.NavigateTo(MenuType.OutsideMenu);
            }

            Console.ReadKey(true);
            return MenuState.Back;
        }

    }
}
