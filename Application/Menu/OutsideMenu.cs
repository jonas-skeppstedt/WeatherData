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
        private readonly WeatherDataService _data;
        private readonly TemporaryService _helper;
        public OutsideMenu(MenuManager menuManager, WeatherDataService weatherDataService, TemporaryService temporaryService) : base(menuManager)
        {
            _data = weatherDataService;
            _helper = temporaryService;
        }

        public override MenuType Type => MenuType.OutsideMenu;

        public override MenuState Show()
        {
            int selected = _menuManager.RenderMenu<OutsideMenuOption>("Outside menu");

            if (selected == -1) return MenuState.Back;

            switch ((OutsideMenuOption)selected) // Placeholders
            {
                case OutsideMenuOption.Avg_temp_and_humidity_per_day_based_on_dates: return _helper.HandleAvgTempBasedOnDate("Ute");
                case OutsideMenuOption.Avg_temp_hottest_to_coldest_day: return MenuState.None;
                case OutsideMenuOption.Avg_humidity_dryest_to_most_humid_day: return MenuState.None;
                case OutsideMenuOption.Least_to_highest_risk_of_mold: return MenuState.None;
                case OutsideMenuOption.Meterological_autumn: return MenuState.None;
                case OutsideMenuOption.Meterological_winter: return MenuState.None;
                default: throw new NotImplementedException();
            }
        }
    }
}
