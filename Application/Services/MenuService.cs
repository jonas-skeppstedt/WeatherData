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
           => RenderItem.StringType(_data.AvgTemperatureDate(date, location));
        public RenderItem HandleHotestToColdestDates(string location) 
            => RenderItem.ListType(_data.HotToColdestDate(location));
        public RenderItem HandleDryToHumidDay(string location) 
            => RenderItem.ListType(_data.DryToHumidDate(location));
        public RenderItem HandleMeterologicalSeason(SeasonTemperature e) 
            => RenderItem.StringType(_data.MeterologicalSeason(e));
        public RenderItem HandleMoldRisk(string location) 
            => RenderItem.ListType(_data.LeastToHighestMoldRisk(location));


        // OverviewMenu: Read file
        public async Task<RenderItem> ReadResultFromFileAsync(string fileName) 
            => RenderItem.ListType(await FileHelper.ReadFromFileAsync($"{fileName}.txt"));


        // OverviewMenu: Write file
        public async Task<RenderItem> WriteAvgValuePerMonthFileAsync(string valueGroup)
        {
            var fileContent = _data.BuildDataForTextFile(valueGroup);

            return await WriteFileAndReturnRenderItemAsync(fileName: valueGroup, fileContent);
        }
        public async Task<RenderItem> WriteMoldRiskAlgorithmAsync(string fileName)
        {
            var fileContent = MoldHelpers.MoldAlgorithmAsString();

            return await WriteFileAndReturnRenderItemAsync(fileName, fileContent);
        }
        public async Task<RenderItem> WriteMeterologicalSeasonAsync(string fileName)
        {
            var autumnMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Autumn);
            var winterMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Winter);
            var fileContent = new List<string> { autumnMeteroDate, winterMeteroDate };

            return await WriteFileAndReturnRenderItemAsync(fileName, fileContent);
        }
        public async Task<RenderItem> WriteFullFileAsync(string fileName)
        {
            var fileContent = new List<string>();

            var temp = _data.BuildDataForTextFile("temperature");
            var humidity = _data.BuildDataForTextFile("humidity");
            var moldRisk = _data.BuildDataForTextFile("moldrisk");
            var moldRiskAlgorithm = MoldHelpers.MoldAlgorithmAsString();
            var autumnMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Autumn);
            var winterMeteroDate = _data.MeterologicalSeason(SeasonTemperature.Winter);

            fileContent.AddRange(temp);
            fileContent.AddRange(humidity);
            fileContent.AddRange(moldRisk);
            fileContent.AddRange(moldRiskAlgorithm);
            fileContent.Add(autumnMeteroDate);
            fileContent.Add(winterMeteroDate);

            return await WriteFileAndReturnRenderItemAsync(fileName, fileContent);
        }
        
        
        // Helper
        private async Task<RenderItem> WriteFileAndReturnRenderItemAsync(string fileName, List<string> fileContent)
        {
            await FileHelper.WriteToFileAsync($"{fileName}.txt", fileContent);

            return RenderItem.StringType($"Written data to file: {fileName}.txt");
        }
    }
}
