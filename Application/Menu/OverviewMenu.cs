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
                case OverviewMenuOption.Avg_temp_outside_and_inside_per_month: return HandleAvgValuePerMonth("temperature");
                case OverviewMenuOption.Avg_humidity_outside_and_inside_per_month: return HandleAvgValuePerMonth("humidity");
                case OverviewMenuOption.Avg_moldrisk_outside_and_inside_per_month: return HandleAvgValuePerMonth("moldrisk");
                case OverviewMenuOption.Meterological_seasons_2016: return HandleMeterologicalSeason();
                case OverviewMenuOption.Mold_risk_algorithm: return HandleMoldRiskAlgorithm();
                case OverviewMenuOption.Full_textfile: return HandleFullFile();
                default: throw new NotImplementedException();
            }
        }

        private MenuState HandleAvgValuePerMonth(string valueGroup)
        {
            return _menuManager.overviewMenuAlternative == "(READ)"
                ? _menuService.ReadAvgValuePerMonthFile(valueGroup)
                : _menuService.WriteAvgValuePerMonthFile(valueGroup);
        }

        private MenuState HandleMoldRiskAlgorithm()
        {
            return _menuManager.overviewMenuAlternative == "(READ)"
                ? _menuService.ReadMoldRiskAlgorithm()
                : _menuService.WriteMoldRiskAlgorithm();
        }

        private MenuState HandleMeterologicalSeason()
        {
            return _menuManager.overviewMenuAlternative == "(READ)"
                ? _menuService.ReadMeterologicalSeason()
                : _menuService.WriteMeterologicalSeason();
        }

        private MenuState HandleFullFile()
        {
            return _menuManager.overviewMenuAlternative == "(READ)"
                ? _menuService.ReadFullFile()
                : _menuService.WriteFullFile();
        }

    }
}
