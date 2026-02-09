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
        public InsideMenu(MenuManager menuManager, WeatherDataService weatherDataService) : base(menuManager)
        {
            _data = weatherDataService;
        }

        public override MenuType Type => MenuType.InsideMenu;

        public override MenuState Show()
        {
            int selected = _menuManager.RenderMenu<InsideMenuOption>("Inside menu");

            if (selected == -1) return MenuState.Back;

            switch ((InsideMenuOption)selected) // Placeholders
            {
                case InsideMenuOption.Avg_temp_based_on_date: return HandleAvgTempBasedOnDate();
                case InsideMenuOption.Avg_temp_hottest_to_coldest_day: return MenuState.None;
                case InsideMenuOption.Avg_humidity_dryest_to_most_humid_day: return MenuState.None;
                case InsideMenuOption.Least_to_highest_risk_of_mold: return MenuState.None;
                default: throw new NotImplementedException();
            }
        }

        private MenuState HandleAvgTempBasedOnDate()
        {
            string date = "";
            var regex = new Regex(@"\d{4}-\d{2}-\d{2}");

            do
            {
                date = _menuManager.RenderPromt("Enter a valid date (yyyy-MM-dd): "); // Save promt as property DRY?

            } while (string.IsNullOrEmpty(date) || !regex.Match(date).Success);

            string avgTemp = _data.AvgTemperatureDay(date, "Inne");

            _menuManager.RenderResult(avgTemp);

            return MenuState.None;
        }
    }
}
