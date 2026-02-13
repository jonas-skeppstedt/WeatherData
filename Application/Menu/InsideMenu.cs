using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Application.Services;
using WeatherData.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WeatherData.Application.Menu
{
    internal class InsideMenu : MenuBase
    {
        
        private readonly MenuService _menuService;
        public InsideMenu(MenuManager menuManager, MenuService menuService) : base(menuManager)
        {
            _menuService = menuService;
        }

        public override MenuType Type => MenuType.InsideMenu;

        public override MenuState Show()
        {
            int selected = _menuManager.RenderMenu<InsideMenuOption>("Inside menu");

            if (selected == -1) return MenuState.Back;

            switch ((InsideMenuOption)selected)
            {
                case InsideMenuOption.Avg_temp_based_on_date: _menuService.HandleAvgTempBasedOnDate("Inne"); break;
                case InsideMenuOption.Avg_temp_hottest_to_coldest_day: _menuService.HandleHotestToColdestDates("Inne"); break;
                case InsideMenuOption.Avg_humidity_dryest_to_most_humid_day: _menuService.HandleDryToHumidDay("Inne"); break;
                case InsideMenuOption.Least_to_highest_risk_of_mold: _menuService.HandleMoldRisk("Inne"); break;
                default: throw new NotImplementedException();
            }

            return MenuState.None;
        }

    }
}
