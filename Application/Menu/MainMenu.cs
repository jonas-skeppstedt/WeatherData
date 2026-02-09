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
            int selection = _menuManager.RenderMenu<MainMenuOption>("Main menu");

            if (selection == -1) selection = (int)MainMenuOption.Exit;

            switch ((MainMenuOption)selection)
            {
                case MainMenuOption.Inside: return _menuManager.NavigateTo(MenuType.InsideMenu);
                case MainMenuOption.Outside: return _menuManager.NavigateTo(MenuType.OutsideMenu);
                case MainMenuOption.Overview: return _menuManager.NavigateTo(MenuType.ReadOrWriteMenu);
                case MainMenuOption.Exit: return _menuManager.NavigateTo(MenuType.ExitMenu);
            }

            return MenuState.None;
        }

    }
}
