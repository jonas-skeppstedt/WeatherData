using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Enums;
using WeatherData.Helpers;

namespace WeatherData.Application.Services
{
    internal class MenuService
    {
        private readonly MenuManager _menuManager;
        private readonly WeatherDataService _data;
        public MenuService(MenuManager menuManager, WeatherDataService weatherDataService)
        {
            _menuManager = menuManager;
            _data = weatherDataService;
        }

        public MenuState HandleAvgTempBasedOnDate(string location)
        {
            string date = "";
            var regex = new Regex(@"\d{4}-\d{2}-\d{2}");

            do
            {
                date = _menuManager.RenderPrompt("Enter a valid date (yyyy-MM-dd): "); // Save prompt as property DRY?

            } while (string.IsNullOrEmpty(date) || !regex.Match(date).Success);

            string avgTemp = _data.AvgTemperatureDay(date, location);

            _menuManager.RenderResult(avgTemp);

            return MenuState.None;
        }
        public MenuState HandleHotestToColdestDates(string location)
        {
            var result = _data.HotToColdestDay(location);

            _menuManager.RenderResult(result);

            return MenuState.None;
        }
        public MenuState HandleDryToHumidDay(string location)
        {
            var result = _data.DryToHumidDay(location);

            _menuManager.RenderResult(result);

            return MenuState.None;
        }
        public MenuState HandleMeterologicalSeason(SeasonTemperature e)
        {
            var result = _data.MeterologicalSeason(e);

            _menuManager.RenderResult(result);

            return MenuState.None;
        }
        public MenuState HandleMoldRisk(string location)
        {
            var result = _data.LeastToHighestMoldRisk(location);

            _menuManager.RenderResult(result);

            return MenuState.None;
        }


        // Read file
        public void ReadResultFromFile(string valueGroup)
        {
            string fileName = valueGroup.Contains(".txt")
                ? valueGroup
                : $"{valueGroup}.txt";

            var result = FileHelper.ReadFromFile(fileName);

            _menuManager.RenderResult(result);
        }


        // Write file
        public void WriteAvgValuePerMonthFile(string valueGroup)
        {
            var result = _data.BuildDataForTextFile(valueGroup);

            FileHelper.WriteToFile($"{valueGroup}.txt", result);
        }
        public void WriteMoldRiskAlgorithm()
        {
            var result = MoldHelpers.MoldAlgorithmAsString();

            FileHelper.WriteToFile("moldriskalgorithm.txt", result);
        }
        public void WriteMeterologicalSeason()
        {
            var autumnMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Autumn);
            var winterMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Winter);
            var resultList = new List<string> { autumnMeteroDate, winterMeteroDate };

            FileHelper.WriteToFile("meterologicalseason.txt", resultList);
        }
        public void WriteFullFile()
        {
            var result = new List<string>();

            var temp = _data.BuildDataForTextFile("temperature");
            var humidity = _data.BuildDataForTextFile("humidity");
            var moldRisk = _data.BuildDataForTextFile("moldrisk");
            var moldRiskAlgorithm = MoldHelpers.MoldAlgorithmAsString();
            var autumnMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Autumn);
            var winterMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Winter);

            result.AddRange(temp);
            result.AddRange(humidity);
            result.AddRange(moldRisk);
            result.AddRange(moldRiskAlgorithm);
            result.Add(autumnMeteroDate);
            result.Add(winterMeteroDate);

            FileHelper.WriteToFile("fullfile.txt", result);
        }

    }
}
