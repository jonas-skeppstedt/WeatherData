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
    internal class OutsideMenu : MenuBase
    {
        
        private readonly MenuService _menuService;
        public OutsideMenu(MenuManager menuManager, MenuService menuService) : base(menuManager)
        {
            _menuService = menuService;
        }

        public override MenuType Type => MenuType.OutsideMenu;

        public override MenuState Show()
        {
            int selected = _menuManager.RenderMenu<OutsideMenuOption>("Outside menu");

            if (selected == -1) return MenuState.Back;

            switch ((OutsideMenuOption)selected)
            {
                case OutsideMenuOption.Avg_temp_and_humidity_per_day_based_on_dates: _menuService.HandleAvgTempBasedOnDate("Ute"); break;
                case OutsideMenuOption.Avg_temp_hottest_to_coldest_day: _menuService.HandleHotestToColdestDates("Ute"); break;
                case OutsideMenuOption.Avg_humidity_dryest_to_most_humid_day: _menuService.HandleDryToHumidDay("Ute"); break;
                case OutsideMenuOption.Least_to_highest_risk_of_mold: _menuService.HandleMoldRisk("Ute"); break;
                case OutsideMenuOption.Meterological_autumn: _menuService.HandleMeterologicalSeason(SeasonTemperature.Autumn); break;
                case OutsideMenuOption.Meterological_winter: _menuService.HandleMeterologicalSeason(SeasonTemperature.Winter); break;
                default: throw new NotImplementedException();
            }

            return MenuState.None;
        }
    }
}
