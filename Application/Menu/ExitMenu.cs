using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Enums;

namespace WeatherData.Application.Menu
{
    internal class ExitMenu : MenuBase
    {
        public override MenuType Type => MenuType.ExitMenu;

        public ExitMenu(MenuManager menuManager) : base(menuManager)
        {
        }

        public override MenuState Show()
        {
            int selected = _menuManager.RenderMenu<ExitMenuOption>("Exit menu");

            if (selected == -1) return MenuState.Back;

            switch ((ExitMenuOption)selected)
            {
                case ExitMenuOption.Cancel: return MenuState.Back;
                case ExitMenuOption.Exit_application: return MenuState.Quit;
            }

            return MenuState.None;
        }
    }
}
