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
        private readonly FileService _fileService;
        public MenuService(MenuManager menuManager, WeatherDataService weatherDataService, FileService fileService)
        {
            _menuManager = menuManager;
            _data = weatherDataService;
            _fileService = fileService;
        }

        public MenuState HandleAvgTempBasedOnDate(string location)
        {
            string date = "";
            var regex = new Regex(@"\d{4}-\d{2}-\d{2}");

            do
            {
                date = _menuManager.RenderPromt("Enter a valid date (yyyy-MM-dd): "); // Save promt as property DRY?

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
        // overview
        public MenuState HandleAvgValuePerMonth(string valueGroup)
        {
            var result = _data.BuildDataForTextFile(valueGroup);

            _menuManager.RenderResult(result);

            return MenuState.None;
        }

        

        public MenuState HandleMeterologicalSeason()
        {
            var autumnMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Autumn);
            var winterMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Winter);
            var resultList = new List<string> { autumnMeteroDate, winterMeteroDate };

            _menuManager.RenderResult(resultList);

            return MenuState.None;
        }



        // Read file
        public MenuState ReadAvgValuePerMonthFile(string valueGroup)
        {
            var result = _fileService.ReadFromFile($"{valueGroup}.txt");

            _menuManager.RenderResult(result);

            return MenuState.None;
        }
        public MenuState ReadMoldRiskAlgorithm()
        {
            var result = _fileService.ReadFromFile("moldriskalgorithm.txt");

            _menuManager.RenderResult(result);

            return MenuState.None;
        }
        public MenuState ReadMeterologicalSeason()
        {
            var result = _fileService.ReadFromFile("meterologicalseason.txt");

            _menuManager.RenderResult(result);

            return MenuState.None;
        }
        public MenuState ReadFullFile()
        {
            var result = _fileService.ReadFromFile("fullfile.txt");

            _menuManager.RenderResult(result);

            return MenuState.None;
        }

        // Write file
        public MenuState WriteAvgValuePerMonthFile(string valueGroup)
        {
            var result = _data.BuildDataForTextFile(valueGroup);

            _fileService.WriteToFile($"{valueGroup}.txt", result);

            return MenuState.None;
        }
        public MenuState WriteMoldRiskAlgorithm()
        {
            var result = MoldHelpers.MoldAlgorithmAsString();

            _fileService.WriteToFile("moldriskalgorithm.txt", result);

            return MenuState.None;
        }
        public MenuState WriteMeterologicalSeason()
        {
            var autumnMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Autumn);
            var winterMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Winter);
            var resultList = new List<string> { autumnMeteroDate, winterMeteroDate };

            _fileService.WriteToFile("meterologicalseason.txt", resultList);

            return MenuState.None;
        }
        public MenuState WriteFullFile()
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

            _fileService.WriteToFile("fullfile.txt", result);

            return MenuState.None;
        }

    }
}
