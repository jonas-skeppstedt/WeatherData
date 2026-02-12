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
                case OutsideMenuOption.Avg_temp_and_humidity_per_day_based_on_dates: return _menuService.HandleAvgTempBasedOnDate("Ute");
                case OutsideMenuOption.Avg_temp_hottest_to_coldest_day: return _menuService.HandleHotestToColdestDates("Ute");
                case OutsideMenuOption.Avg_humidity_dryest_to_most_humid_day: return _menuService.HandleDryToHumidDay("Ute");
                case OutsideMenuOption.Least_to_highest_risk_of_mold: return _menuService.HandleMoldRisk("Ute");
                case OutsideMenuOption.Meterological_autumn: return _menuService.HandleMeterologicalSeason(SeasonTemperature.Autumn);
                case OutsideMenuOption.Meterological_winter: return _menuService.HandleMeterologicalSeason(SeasonTemperature.Winter);
                default: throw new NotImplementedException();
            }
        }
    }
}
