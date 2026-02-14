using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Application.Interfaces;
using WeatherData.Application.Presentation;
using WeatherData.Application.Services;
using WeatherData.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WeatherData.Application.Menu
{
    internal class InsideMenu : MenuBase
    {
        public override MenuType Type => MenuType.InsideMenu;
        private readonly MenuService _menuService;
        
        public InsideMenu(MenuManager menuManager, MenuService menuService) : base(menuManager)
        {
            _menuService = menuService;
        }

        public override Task<MenuState> Show()
        {
            int selection = RenderMenuAndHandleInput<InsideMenuOption>("Inside menu");

            if (IsMenuStateBack(selection)) 
                return Task.FromResult(MenuState.Back);

            var renderItem = (InsideMenuOption)selection switch
            {
                InsideMenuOption.Avg_temp_based_on_date => RenderPromptAndHandleInput(),
                InsideMenuOption.Avg_temp_hottest_to_coldest_day => _menuService.HandleHotestToColdestDates("Inne"),
                InsideMenuOption.Avg_humidity_dryest_to_most_humid_day => _menuService.HandleDryToHumidDay("Inne"),
                InsideMenuOption.Least_to_highest_risk_of_mold => _menuService.HandleMoldRisk("Inne"),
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

            return _menuService.HandleAvgTempBasedOnDate(date!, "Inne");
        }
    }
}
