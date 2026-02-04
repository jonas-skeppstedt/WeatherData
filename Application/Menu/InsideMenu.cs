using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Enums;

namespace WeatherData.Application.Menu
{
    internal class InsideMenu : MenuBase
    {
        public InsideMenu(MenuManager menuManager) : base(menuManager)
        {
        }

        public override MenuType Type => MenuType.InsideMenu;

        public override MenuState Show()
        {

            Console.WriteLine("Inside menu");
            Console.ReadKey(true);
            return MenuState.Back;
        }
    }
}
