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
            int selection = RenderMenuAndHandleInput<ExitMenuOption>("Exit menu");

            if (IsMenuStateBack(selection)) 
                return MenuState.Back;

            return (ExitMenuOption)selection switch
            {
                ExitMenuOption.Cancel => MenuState.Back,
                ExitMenuOption.Exit_application => MenuState.Quit,
                _ => throw new NotImplementedException()
            };
        }
    }
}
