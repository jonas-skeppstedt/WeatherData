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
        private readonly MenuService _menuService;
        public override MenuType Type => MenuType.OverviewMenu;

        public OverviewMenu(MenuManager menuManager, MenuService menuService) : base(menuManager)
        {
            _menuService = menuService;
        }

        public override MenuState Show()
        {
            string menuHeader = $"Overview menu {_menuManager.overviewMenuAlternative}";

            int selected = _menuManager.RenderMenu<OverviewMenuOption>(menuHeader);

            if (selected == -1) return MenuState.Back;

            switch ((OverviewMenuOption)selected)
            {
                case OverviewMenuOption.Avg_temp_outside_and_inside_per_month: return _menuService.HandleAvgValuePerMonth("temp");
                case OverviewMenuOption.Avg_humidity_outside_and_inside_per_month: return _menuService.HandleAvgValuePerMonth("humidity");
                case OverviewMenuOption.Avg_moldrisk_outside_and_inside_per_month: return _menuService.HandleAvgValuePerMonth("moldrisk");
                case OverviewMenuOption.Meterological_seasons_2016: return _menuService.HandleMeterologicalSeason();
                case OverviewMenuOption.Mold_risk_algorithm: return _menuService.HandleMoldRiskAlgorithm();
                case OverviewMenuOption.Full_textfile: return MenuState.None;
                default: throw new NotImplementedException();
            }
        }
    }
}
