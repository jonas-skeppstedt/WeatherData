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
                case OverviewMenuOption.Avg_temp_outside_and_inside_per_month: HandleAvgValuePerMonth("temperature"); break;
                case OverviewMenuOption.Avg_humidity_outside_and_inside_per_month: HandleAvgValuePerMonth("humidity"); break;
                case OverviewMenuOption.Avg_moldrisk_outside_and_inside_per_month: HandleAvgValuePerMonth("moldrisk"); break;
                case OverviewMenuOption.Meterological_seasons_2016: HandleMeterologicalSeason(); break;
                case OverviewMenuOption.Mold_risk_algorithm: HandleMoldRiskAlgorithm(); break;
                case OverviewMenuOption.Full_textfile: HandleFullFile(); break;
                default: throw new NotImplementedException();
            }

            return MenuState.None;
        }

        private void HandleAvgValuePerMonth(string valueGroup)
        {
            if (_menuManager.overviewMenuAlternative == "(READ)")
            {
                _menuService.ReadResultFromFile(valueGroup);
            }
            else
            {
                _menuService.WriteAvgValuePerMonthFile(valueGroup);
            }
        }

        private void HandleMoldRiskAlgorithm()
        {
            if (_menuManager.overviewMenuAlternative == "(READ)")
            {
                _menuService.ReadResultFromFile("moldriskalgorithm.txt");
            }
            else
            {
                _menuService.WriteMoldRiskAlgorithm();
            }
        }

        private void HandleMeterologicalSeason()
        {
            if (_menuManager.overviewMenuAlternative == "(READ)")
            {
                _menuService.ReadResultFromFile("meterologicalseason.txt");
            }
            else
            {
                _menuService.WriteMeterologicalSeason();
            }
        }

        private void HandleFullFile()
        {
            if (_menuManager.overviewMenuAlternative == "(READ)")
            {
                _menuService.ReadResultFromFile("fullfile.txt");
            }
            else
            {
                _menuService.WriteFullFile();
            }
        }

    }
}
