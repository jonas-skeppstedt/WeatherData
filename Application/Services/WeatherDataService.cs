using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WeatherData.Enums;
using WeatherData.Helpers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WeatherData.Application.Services
{
    internal class WeatherDataService
    {
        private readonly List<string> _tempdata;

        private WeatherDataService(List<string> tempdata)
        {
            _tempdata = tempdata;
        }

        // Setup
        public static async Task<WeatherDataService> CreateAsync()
        {
            var tempdata = await GetSpecifiedDataAsync();
            return new WeatherDataService(tempdata);
        }
        private static async Task<List<string>> GetSpecifiedDataAsync()
        {
            List<string> basetempdata = await FileHelper.ReadFromFileAsync("tempdata.txt");
            var regex = new Regex(@"^(?<date>2016-(0[6-9]|1[0-2])-\d{2}).(?<time>([01]\d|2[0-3]):[0-5]\d:[0-5]\d).(?<location>Inne|Ute).(?<temperature>-?\d+\.\d+).(?<humidity>\d{2})$");

            List<string> tempdata = new List<string>();

            foreach (var line in basetempdata)
            {
                var match = regex.Match(line);

                if (!match.Success)
                    continue;

                if (!DateTime.TryParse(match.Groups["date"].Value, out DateTime _)) 
                    continue;
                        
                tempdata.Add(line);
            }

            return tempdata;
        }


        // Temperature
        public string AvgTemperatureDate(string date, string location)
        {
            var regex = new Regex($@"^(?<date>{date}).(?<time>([01]\d|2[0-3]):[0-5]\d:[0-5]\d).(?<location>{location}).(?<temperature>-?\d+\.\d+).(?<humidity>\d{{2}})$");

            List<double> temperatures = new List<double>();

            foreach (string row in _tempdata)
            {
                var match = regex.Match(row);

                if (!match.Success)
                    continue;

                temperatures.Add(double.Parse(match.Groups["temperature"].Value.Replace(".", ",")));
            }

            string englishLocation = (location.ToLower() == "inne" ? "inside" : "outside");

            if (!temperatures.Any())
            {
                return englishLocation == "inside"
                    ? $"There is no temperature data '{englishLocation}' for the selected date '{date}'."
                    : $"There is no temperature or humidity data '{englishLocation}' for the selected date '{date}'.";
            }

            double avgTemp = temperatures.Average();

            if (englishLocation == "inside")
            {
                return $"Average temperature '{englishLocation}' for the selected date '{date}' is {avgTemp:F2} degrees!";
            }

            double avgHumidity = AvgHumidityDate(regex, englishLocation);

            return $"Average temperature and humidity '{englishLocation}' for the selected date '{date}' is {avgTemp:F2} degrees and {avgHumidity:F2}% humidity!";
        }
        public List<string> HotToColdestDate(string location)
        {
            var dateAndTemperature = BuildBaseDictionary(location, "temperature");
            var avgTempPerDate = BuildAverageDictionary(dateAndTemperature);

            List<string> result = avgTempPerDate
                .OrderByDescending(d => d.Value)
                .Select(d => $"Date: {d.Key} average temperature: {d.Value:F2} degrees")
                .ToList();

            return result;
        }


        // Humidity
        public double AvgHumidityDate(Regex regex, string englishLocation)
        {
            List<int> humidities = new List<int>();

            foreach (string row in _tempdata)
            {
                var match = regex.Match(row);

                if (!match.Success)
                    continue;

                humidities.Add(int.Parse(match.Groups["humidity"].Value));
            }

            return humidities.Average();
        }
        public List<string> DryToHumidDate(string location)
        {
            var dateAndHumidity = BuildBaseDictionary(location, "humidity");
            var avgHumidityPerDate = BuildAverageDictionary(dateAndHumidity);

            List<string> result = avgHumidityPerDate
                .OrderBy(d => d.Value)
                .Select(d => $"Date: {d.Key} average humidity: {d.Value:F2}%")
                .ToList();

            return result;
        }


        // Mold
        public List<string> LeastToHighestMoldRisk(string location)
        {
            var baseDict = BuildBaseDictionary(location, "moldrisk");
            var riskDict = BuildAverageDictionary(baseDict);

            List<string> result = riskDict
                .OrderBy(d => d.Value)
                .Select(d => $"Date: {d.Key} mold risk: {d.Value:F2}%")
                .ToList();

            return result;
        }


        // Meterological information
        public string MeterologicalSeason(SeasonTemperature seasonTemp)
        {
            var tempDict = BuildBaseDictionary("Ute", "temperature");
            var avgTempDict = BuildAverageDictionary(tempDict);

            DateTime earliestSeasonDate = seasonTemp switch
            {
                SeasonTemperature.Autumn => new DateTime(2016, 08, 01),
                SeasonTemperature.Winter => DateTime.MinValue,
                _ => throw new NotImplementedException()
            };

            string result = "";

            for (int i = 0; i < avgTempDict.Count - 4; i++)
            {
                if (DateTime.Parse(avgTempDict.ElementAt(i).Key) < earliestSeasonDate || avgTempDict.ElementAt(i).Value > (int)seasonTemp)
                    continue;

                bool success = true;

                for (int j = i; j < i + 5; j++)
                {
                    if (avgTempDict.ElementAt(j).Value > (int)seasonTemp)
                    {
                        success = false;
                        break;
                    }
                }

                if (!success) 
                    continue;

                result = avgTempDict.ElementAt(i + 4).Key;
                break;
            }

            return string.IsNullOrEmpty(result) 
                ? $"{seasonTemp} never began"
                : $"{seasonTemp} began on {result}";
        }


        // Text file
        public List<string> BuildDataForTextFile(string valueGroup)
        {
            var insideDict = BuildBaseDictionary("Inne", valueGroup);
            var outsideDict = BuildBaseDictionary("Ute", valueGroup);

            var insideMonthAverages = insideDict
                .GroupBy(m => m.Key.Substring(5, 2))
                .ToDictionary(g => g.Key, g => g.SelectMany(kv => kv.Value).Average());
            var outsideMonthAverages = outsideDict
                .GroupBy(m => m.Key.Substring(5, 2))
                .ToDictionary(g => g.Key, g => g.SelectMany(kv => kv.Value).Average());

            string value = valueGroup switch
            {
                "temperature" => " degrees",
                "humidity" => "% humidity",
                "moldrisk" => "% moldrisk",
                _ => throw new NotImplementedException()
            };

            List<string> list = new();

            list.Add($"Inside {valueGroup}");
            foreach (var kv in insideMonthAverages)
            {
                list.Add($"\t{kv.Key}: {kv.Value:F2}{value}");
            }

            list.Add($"Outside {valueGroup}");
            foreach (var kv in outsideMonthAverages)
            {
                list.Add($"\t{kv.Key}: {kv.Value:F2}{value}");
            }

            return list;
        }
        
        
        //Class helpers
        private Dictionary<string, List<double>> BuildBaseDictionary(string location, string valueGroup)
        {
            var regex = new Regex($@"^(?<date>2016-(0[6-9]|1[0-2])-\d{{2}}).(?<time>([01]\d|2[0-3]):[0-5]\d:[0-5]\d).(?<location>{location}).(?<temperature>-?\d+\.\d+).(?<humidity>\d{{2}})$");

            var dateAndValue = new Dictionary<string, List<double>>();

            foreach (string row in _tempdata)
            {
                var match = regex.Match(row);

                if (!match.Success)
                    continue;

                string date = match.Groups["date"].Value;
                double value = valueGroup == "moldrisk"
                    ? MoldHelpers.MoldRisk(double.Parse(match.Groups["temperature"].Value.Replace(".", ",")), double.Parse(match.Groups["humidity"].Value.Replace(".", ",")))
                    : double.Parse(match.Groups[valueGroup].Value.Replace(".", ","));

                if (dateAndValue.ContainsKey(date))
                {
                    dateAndValue[date].Add(value);
                }
                else
                {
                    dateAndValue[date] = new List<double> { value };
                }
            }

            return dateAndValue;
        }
        private Dictionary<string, double> BuildAverageDictionary(Dictionary<string, List<double>> dict)
        {
            var avgWeatherInfoPerDate = new Dictionary<string, double>();

            for (int i = 0; i < dict.Count; i++)
            {
                avgWeatherInfoPerDate.Add(dict.ElementAt(i).Key, dict.ElementAt(i).Value.Average());
            }

            return avgWeatherInfoPerDate;
        }
    }
}
