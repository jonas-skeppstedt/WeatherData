using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Application.Presentation;
using WeatherData.Application.Services;
using WeatherData.Enums;

namespace WeatherData.Application.Menu
{
    internal class OutsideMenu : MenuBase
    {
        public override MenuType Type => MenuType.OutsideMenu;
        private readonly MenuService _menuService;
        
        public OutsideMenu(MenuManager menuManager, MenuService menuService) : base(menuManager)
        {
            _menuService = menuService;
        }

        public override Task<MenuState> Show()
        {
            int selection = RenderMenuAndHandleInput<OutsideMenuOption>("Outside menu");

            if (IsMenuStateBack(selection)) 
                return Task.FromResult(MenuState.Back);

            var renderItem = (OutsideMenuOption)selection switch
            {
                OutsideMenuOption.Avg_temp_and_humidity_based_on_date => RenderPromptAndHandleInput(),
                OutsideMenuOption.Avg_temp_hottest_to_coldest_day => _menuService.HandleHotestToColdestDates("Ute"),
                OutsideMenuOption.Avg_humidity_dryest_to_most_humid_day => _menuService.HandleDryToHumidDay("Ute"),
                OutsideMenuOption.Least_to_highest_risk_of_mold => _menuService.HandleMoldRisk("Ute"),
                OutsideMenuOption.Meterological_autumn => _menuService.HandleMeterologicalSeason(SeasonTemperature.Autumn),
                OutsideMenuOption.Meterological_winter => _menuService.HandleMeterologicalSeason(SeasonTemperature.Winter),
                _ => throw new NotImplementedException()
            };

            _menuManager.Render(renderItem);

            return Task.FromResult(MenuState.None);
        }

        private RenderItem RenderPromptAndHandleInput()
        {
            _menuManager.Render(RenderItem.PromptType("Enter a valid date (yyyy-MM-dd): "));

            var (isValidDate, date, errorMessage) = ReadDateInputAndValidate();
            
            if (!isValidDate)
            {
                return RenderItem.StringType(errorMessage!);
            }

            return _menuService.HandleAvgTempBasedOnDate(date!, "Ute");
        }
    }
}
