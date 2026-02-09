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
        private readonly WeatherDataService _data;
        private readonly TemporaryService _helper;
        public InsideMenu(MenuManager menuManager, WeatherDataService weatherDataService, TemporaryService temporaryService) : base(menuManager)
        {
            _data = weatherDataService;
            _helper = temporaryService;
        }

        public override MenuType Type => MenuType.InsideMenu;

        public override MenuState Show()
        {
            int selected = _menuManager.RenderMenu<InsideMenuOption>("Inside menu");

            if (selected == -1) return MenuState.Back;

            switch ((InsideMenuOption)selected) // Placeholders
            {
                case InsideMenuOption.Avg_temp_based_on_date: return _helper.HandleAvgTempBasedOnDate("Inne");
                case InsideMenuOption.Avg_temp_hottest_to_coldest_day: return MenuState.None;
                case InsideMenuOption.Avg_humidity_dryest_to_most_humid_day: return MenuState.None;
                case InsideMenuOption.Least_to_highest_risk_of_mold: return MenuState.None;
                default: throw new NotImplementedException();
            }
        }

    }
}
