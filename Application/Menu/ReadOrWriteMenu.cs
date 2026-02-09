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
            int selected = _menuManager.RenderMenu<ReadOrWriteOption>("Overview menu");

            if (selected == -1) return MenuState.Back;

            _menuManager.overviewMenuAlternative = (ReadOrWriteOption)selected == ReadOrWriteOption.Read
                ? "(READ)"
                : "(WRITE)";

            switch ((ReadOrWriteOption)selected) // Placeholders
            {
                case ReadOrWriteOption.Read: 
                case ReadOrWriteOption.Write: return _menuManager.NavigateTo(MenuType.OverviewMenu);
                default: throw new NotImplementedException();
            }
        }
    }
}
