using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WeatherData.Application.Core;
using WeatherData.Application.Presentation;
using WeatherData.Enums;
using WeatherData.Helpers;

namespace WeatherData.Application.Services
{
    internal class MenuService
    {
        private readonly WeatherDataService _data;
        public MenuService(WeatherDataService weatherDataService)
        {
            _data = weatherDataService;
        }

        // InsideMenu & OutsideMenu methods
        public RenderItem HandleAvgTempBasedOnDate(string date, string location)
           => RenderItem.StringType(_data.AvgTemperatureDay(date, location));
        public RenderItem HandleHotestToColdestDates(string location) 
            => RenderItem.ListType(_data.HotToColdestDay(location));
        public RenderItem HandleDryToHumidDay(string location) 
            => RenderItem.ListType(_data.DryToHumidDay(location));
        public RenderItem HandleMeterologicalSeason(SeasonTemperature e) 
            => RenderItem.StringType(_data.MeterologicalSeason(e));
        public RenderItem HandleMoldRisk(string location) 
            => RenderItem.ListType(_data.LeastToHighestMoldRisk(location));


        // OverviewMenu: Read file
        public RenderItem ReadResultFromFile(string fileName) 
            => RenderItem.ListType(FileHelper.ReadFromFile($"{fileName}.txt"));


        // OverviewMenu: Write file
        public RenderItem WriteAvgValuePerMonthFile(string valueGroup)
        {
            var result = _data.BuildDataForTextFile(valueGroup);

            return WriteFileAndReturnRenderItem(fileName: valueGroup, result);
        }
        public RenderItem WriteMoldRiskAlgorithm(string fileName)
        {
            var result = MoldHelpers.MoldAlgorithmAsString();

            return WriteFileAndReturnRenderItem(fileName, result);
        }
        public RenderItem WriteMeterologicalSeason(string fileName)
        {
            var autumnMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Autumn);
            var winterMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Winter);
            var result = new List<string> { autumnMeteroDate, winterMeteroDate };

            return WriteFileAndReturnRenderItem(fileName, result);
        }
        public RenderItem WriteFullFile(string fileName)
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

            return WriteFileAndReturnRenderItem(fileName, result);
        }
        
        
        // Helper
        private RenderItem WriteFileAndReturnRenderItem(string fileName, List<string> result)
        {
            FileHelper.WriteToFile($"{fileName}.txt", result);

            return RenderItem.StringType($"Written data to file: {fileName}.txt");
        }
    }
}
