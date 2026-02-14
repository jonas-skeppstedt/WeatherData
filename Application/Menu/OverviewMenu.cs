using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Application.Presentation;
using WeatherData.Application.Services;
using WeatherData.Enums;

namespace WeatherData.Application.Menu
{
    internal class OverviewMenu : MenuBase
    {
        public override MenuType Type => MenuType.OverviewMenu;
        private readonly MenuService _menuService;

        public OverviewMenu(MenuManager menuManager, MenuService menuService) : base(menuManager)
        {
            _menuService = menuService;
        }

        public override MenuState Show()
        {
            int selection = RenderMenuAndHandleInput<OverviewMenuOption>($"Overview menu ({_menuManager.ReadOrWriteMenuOption})");

            if (IsMenuStateBack(selection)) 
                return MenuState.Back;

            var renderItem = (OverviewMenuOption)selection switch
            {
                OverviewMenuOption.Avg_temp_outside_and_inside_per_month => HandleAvgValuePerMonth("temperature"),
                OverviewMenuOption.Avg_humidity_outside_and_inside_per_month => HandleAvgValuePerMonth("humidity"),
                OverviewMenuOption.Avg_moldrisk_outside_and_inside_per_month => HandleAvgValuePerMonth("moldrisk"),
                OverviewMenuOption.Meterological_seasons_2016 => HandleMeterologicalSeason("meterologicalseason"),
                OverviewMenuOption.Mold_risk_algorithm => HandleMoldRiskAlgorithm("moldriskalgorithm"),
                OverviewMenuOption.Full_textfile => HandleFullFile("fullfile"),
                _ => throw new NotImplementedException(),
            };

            _menuManager.Render(renderItem);

            return MenuState.None;
        }

        private RenderItem HandleAvgValuePerMonth(string valueGroup)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
            {
                return ReadResultFromFile(valueGroup);
            }

            return _menuService.WriteAvgValuePerMonthFile(valueGroup);
        }
        private RenderItem HandleMeterologicalSeason(string fileName)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
            {
                return ReadResultFromFile(fileName);
            }

            return _menuService.WriteMeterologicalSeason(fileName);
        }
        private RenderItem HandleMoldRiskAlgorithm(string fileName)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
            {
                return ReadResultFromFile(fileName);
            }

            return _menuService.WriteMoldRiskAlgorithm(fileName);
        }
        private RenderItem HandleFullFile(string fileName)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
            {
                return ReadResultFromFile(fileName);
            }

            return _menuService.WriteFullFile(fileName);
        }


        private RenderItem ReadResultFromFile(string fileName)
        {
            return _menuService.ReadResultFromFile(fileName);
        }
    }
}
