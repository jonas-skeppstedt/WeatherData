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

            var renderItem = (OverviewMenuOption)selection switch
            {
                OverviewMenuOption.Avg_temp_outside_and_inside_per_month => await HandleAvgValuePerMonthAsync("temperature"),
                OverviewMenuOption.Avg_humidity_outside_and_inside_per_month => await HandleAvgValuePerMonthAsync("humidity"),
                OverviewMenuOption.Avg_moldrisk_outside_and_inside_per_month => await HandleAvgValuePerMonthAsync("moldrisk"),
                OverviewMenuOption.Meterological_seasons_2016 => await HandleMeterologicalSeasonAsync("meterologicalseason"),
                OverviewMenuOption.Mold_risk_algorithm => await HandleMoldRiskAlgorithmAsync("moldriskalgorithm"),
                OverviewMenuOption.Full_textfile => await HandleFullFileAsync("fullfile"),
                _ => throw new NotImplementedException(),
            };

            _menuManager.Render(renderItem);

            return MenuState.None;
        }

        private Task<RenderItem> HandleAvgValuePerMonthAsync(string valueGroup)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
                return _menuService.ReadResultFromFileAsync(valueGroup);

            return _menuService.WriteAvgValuePerMonthFileAsync(valueGroup);
        }
        private Task<RenderItem> HandleMeterologicalSeasonAsync(string fileName)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
                return _menuService.ReadResultFromFileAsync(fileName);

            return _menuService.WriteMeterologicalSeasonAsync(fileName);
        }
        private Task<RenderItem> HandleMoldRiskAlgorithmAsync(string fileName)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
                return _menuService.ReadResultFromFileAsync(fileName);

            return _menuService.WriteMoldRiskAlgorithmAsync(fileName);
        }
        private Task<RenderItem> HandleFullFileAsync(string fileName)
        {
            if (_menuManager.ReadOrWriteMenuOption == ReadOrWriteMenuOption.Read)
                return _menuService.ReadResultFromFileAsync(fileName);

            return _menuService.WriteFullFileAsync(fileName);
        }
    }
}
