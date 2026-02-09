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
    internal class OverviewMenu : MenuBase
    {
        private readonly WeatherDataService _data;
        private readonly TemporaryService _helper;
        public override MenuType Type => MenuType.OverviewMenu;

        public OverviewMenu(MenuManager menuManager, WeatherDataService weatherDataService, TemporaryService temporaryService) : base(menuManager)
        {
            _data = weatherDataService;
            _helper = temporaryService;
        }

        public override MenuState Show()
        {
            string menuHeader = $"Overview menu {_menuManager.overviewMenuAlternative}";

            int selected = _menuManager.RenderMenu<OverviewMenuOption>(menuHeader);

            if (selected == -1) return MenuState.Back;

            switch ((OverviewMenuOption)selected) // Placeholders
            {
                case OverviewMenuOption.A:
                case OverviewMenuOption.B:
                case OverviewMenuOption.C:
                case OverviewMenuOption.D: return MenuState.Back;
                default: throw new NotImplementedException();
            }
        }
    }
}
