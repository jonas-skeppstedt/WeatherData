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
        public override MenuType Type => MenuType.MainMenu;

        public override MenuState Show()
        {
            Console.WriteLine("Inne i menyn");

            return MenuState.Back;
        }

    }
}
