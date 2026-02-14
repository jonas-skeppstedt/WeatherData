using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Application.Services;
using WeatherData.Enums;

namespace WeatherData.Application.Menu
{
    internal class ReadOrWriteMenu : MenuBase
    {
        public override MenuType Type => MenuType.ReadOrWriteMenu;

        public ReadOrWriteMenu(MenuManager menuManager) : base(menuManager)
        {
        }

        public override MenuState Show()
        {
            int selection = RenderMenuAndHandleInput<ReadOrWriteMenuOption>("Overview menu");

            if (IsMenuStateBack(selection)) 
                return MenuState.Back;

            _menuManager.ReadOrWriteMenuOption = (ReadOrWriteMenuOption)selection;

            return (ReadOrWriteMenuOption)selection switch
            {
                ReadOrWriteMenuOption.Read or ReadOrWriteMenuOption.Write
                    => _menuManager.NavigateTo(MenuType.OverviewMenu),

                _ => throw new NotImplementedException()
            };
        }
    }
}
