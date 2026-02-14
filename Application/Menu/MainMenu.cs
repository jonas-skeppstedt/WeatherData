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

        public MainMenu(MenuManager menuManager) : base(menuManager)
        {
        }

        public override Task<MenuState> ShowAsync()
        {
            int selection = RenderMenuAndHandleInput<MainMenuOption>("Main menu");

            if (IsMenuStateBack(selection)) 
                selection = (int)MainMenuOption.Exit;

            var state =  (MainMenuOption)selection switch
            {
                MainMenuOption.Inside => _menuManager.NavigateTo(MenuType.InsideMenu),
                MainMenuOption.Outside => _menuManager.NavigateTo(MenuType.OutsideMenu),
                MainMenuOption.Overview => _menuManager.NavigateTo(MenuType.ReadOrWriteMenu),
                MainMenuOption.Exit => _menuManager.NavigateTo(MenuType.ExitMenu),
                _ => throw new NotImplementedException(),
            };

            return Task.FromResult(state);
        }
    }
}
