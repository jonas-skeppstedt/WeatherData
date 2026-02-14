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

        public override Task<MenuState> ShowAsync()
        {
            int selection = RenderMenuAndHandleInput<ExitMenuOption>("Exit menu");

            if (IsMenuStateBack(selection)) 
                return Task.FromResult(MenuState.Back);

            return (ExitMenuOption)selection switch
            {
                ExitMenuOption.Cancel =>  Task.FromResult(MenuState.Back),
                ExitMenuOption.Exit_application => Task.FromResult(MenuState.Quit),
                _ => throw new NotImplementedException()
            };
        }
    }
}
