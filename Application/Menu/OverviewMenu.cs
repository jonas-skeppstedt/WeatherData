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

        public override async Task<MenuState> Show()
        {
            int selection = RenderMenuAndHandleInput<OverviewMenuOption>($"Overview menu ({_menuManager.ReadOrWriteMenuOption})");

            if (IsMenuStateBack(selection)) 
                return MenuState.Back;

            var renderItem = (OverviewMenuOption)selection switch
            {
                OverviewMenuOption.Avg_temp_outside_and_inside_per_month => await HandleAvgValuePerMonth("temperature"),
                OverviewMenuOption.Avg_humidity_outside_and_inside_per_month => await HandleAvgValuePerMonth("humidity"),
                OverviewMenuOption.Avg_moldrisk_outside_and_inside_per_month => await HandleAvgValuePerMonth("moldrisk"),
                OverviewMenuOption.Meterological_seasons_2016 => await HandleMeterologicalSeason("meterologicalseason"),
                OverviewMenuOption.Mold_risk_algorithm => await HandleMoldRiskAlgorithm("moldriskalgorithm"),
                OverviewMenuOption.Full_textfile => await HandleFullFile("fullfile"),
                _ => throw new NotImplementedException(),
            };

            _menuManager.Render(renderItem);

            return MenuState.None;
        }

        private async Task<RenderItem> HandleAvgValuePerMonth(string valueGroup)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
            {
                return await ReadResultFromFile(valueGroup);
            }

            return await _menuService.WriteAvgValuePerMonthFile(valueGroup);
        }

        private async Task<RenderItem> HandleMeterologicalSeason(string fileName)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
            {
                return await ReadResultFromFile(fileName);
            }

            return await _menuService.WriteMeterologicalSeason(fileName);
        }

        private async Task<RenderItem> HandleMoldRiskAlgorithm(string fileName)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
            {
                return await ReadResultFromFile(fileName);
            }

            return await _menuService.WriteMoldRiskAlgorithm(fileName);
        }

        private async Task<RenderItem> HandleFullFile(string fileName)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
            {
                return await ReadResultFromFile(fileName);
            }

            return await _menuService.WriteFullFile(fileName);
        }

        private async Task<RenderItem> ReadResultFromFile(string fileName)
        {
            return await _menuService.ReadResultFromFile(fileName);
        }
    }
}
