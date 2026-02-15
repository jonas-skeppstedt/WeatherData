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

        public override async Task<MenuState> ShowAsync()
        {
            int selection = RenderMenuAndHandleInput<OverviewMenuOption>($"Overview menu ({_menuManager.ReadOrWriteMenuOption})");

            if (IsMenuStateBack(selection))
                return MenuState.Back;

            var menuOption = (OverviewMenuOption)selection;
            var fileName = GetFileName(menuOption);

            var renderItem = _menuManager.ReadOrWriteMenuOption switch
            {
                ReadOrWriteMenuOption.Read => await _menuService.ReadResultFromFileAsync(fileName),
                ReadOrWriteMenuOption.Write => await HandleWriteToFileAsync(menuOption, fileName),
                _ => throw new NotImplementedException(),
            };

            _menuManager.Render(renderItem);

            return MenuState.None;
        }

        private string GetFileName(OverviewMenuOption menuOption)
        {
            return menuOption switch
            {
                OverviewMenuOption.Avg_temp_outside_and_inside_per_month => "temperature",
                OverviewMenuOption.Avg_humidity_outside_and_inside_per_month => "humidity",
                OverviewMenuOption.Avg_moldrisk_outside_and_inside_per_month => "moldrisk",
                OverviewMenuOption.Meterological_seasons_2016 => "meterologicalseason",
                OverviewMenuOption.Mold_risk_algorithm => "moldriskalgorithm",
                OverviewMenuOption.Full_textfile => "fullfile",
                _ => throw new NotImplementedException()
            };
        }
        private Task<RenderItem> HandleWriteToFileAsync(OverviewMenuOption menuOption, string fileName)
        {
            return menuOption switch
            {
                OverviewMenuOption.Avg_temp_outside_and_inside_per_month or
                OverviewMenuOption.Avg_humidity_outside_and_inside_per_month or
                OverviewMenuOption.Avg_moldrisk_outside_and_inside_per_month => _menuService.WriteAvgValuePerMonthFileAsync(fileName),
                OverviewMenuOption.Meterological_seasons_2016 => _menuService.WriteMeterologicalSeasonAsync(fileName),
                OverviewMenuOption.Mold_risk_algorithm => _menuService.WriteMoldRiskAlgorithmAsync(fileName),
                OverviewMenuOption.Full_textfile => _menuService.WriteFullFileAsync(fileName),
                _ => throw new NotImplementedException(),
            };
        }
    }
}
