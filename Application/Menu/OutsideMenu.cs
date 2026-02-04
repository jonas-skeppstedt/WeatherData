using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Enums;

namespace WeatherData.Application.Menu
{
    internal class OutsideMenu : MenuBase
    {
        public OutsideMenu(MenuManager menuManager) : base(menuManager)
        {
        }

        public override MenuType Type => MenuType.OutsideMenu;

        public override MenuState Show()
        {
            
            Console.WriteLine("Outside menu");
            Console.ReadKey(true);
            return MenuState.Back;
        }
    }
}
