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
        private List<string> _tempdata;

        public WeatherDataService()
        {
            _tempdata = GetSpecifiedData();
        }

        // Read File with specified date period
        private List<string> GetSpecifiedData()
        {
            List<string> basetempdata = Helpers.FileReader.ReadLines(Path.Combine(AppContext.BaseDirectory, "Resources", "tempdata.txt"));
            var regex = new Regex(@"(2016-(0[6-9]|1[0-2])-\d{2})");

            List<string> tempdata = new List<string>();

            foreach (var line in basetempdata)
            {
                var match = regex.Match(line);

                if (match.Success)
                {
                    tempdata.Add(line);
                }
            }

            return tempdata;
        }


        // Temperature
        public string AvgTemperatureDay(string date, string location)
        {
            var regex = new Regex($@"(?<date>{date}).(?<time>\d{{2}}\:\d{{2}}\:\d{{2}}).(?<location>{location}).(?<temp>-?\d*\.\d*).(?<humidity>\d{{1,2}})");

            List<double> temperatures = new List<double>();

            foreach (string row in _tempdata)
            {
                var match = regex.Match(row);

                if (match.Success)
                {
                    temperatures.Add(double.Parse(match.Groups["temp"].Value.Replace(".", ",")));
                }
            }

            double avgTemp = 0;
            string englishLocation = (location.ToLower() == "inne" ? "inside" : "outside");

            try
            {
                avgTemp = temperatures.Average();

                string s = "";

                if (englishLocation == "inside")
                {
                    s = $"Average temperature '{englishLocation}' for the selected date '{date}' is {avgTemp:F2} degrees!";
                }
                else
                {
                    double avgHumidities = AvgHumidityDay(regex, englishLocation);

                    s = $"Average temperature and humidity '{englishLocation}' for the selected date '{date}' is {avgTemp:F2} degrees and {avgHumidities:F2}%!";
                }

                return s;
            }
            catch
            {
                string s = "";

                if (englishLocation == "inside")
                {
                    s = $"There is no temperature data '{englishLocation}' for the selected date '{date}'.";
                }
                else 
                { 
                    s = $"There is no temperature or humidity data '{englishLocation}' for the selected date '{date}'.";
                }

                return s;
            }
        }
        public List<string> HotToColdestDay(string location)
        {
            var dateAndTemperature = BuildBaseDictionary(location, "temp");

            var avgTempPerDate = BuildAverageDictionary(dateAndTemperature);

            List<string> result = avgTempPerDate.OrderByDescending(d => d.Value).Select(d => $"Date: {d.Key} average temp: {d.Value:F2} degrees").ToList();

            return result;
        }


        // Humidity
        public double AvgHumidityDay(Regex regex, string englishLocation)
        {
            List<int> humidities = new List<int>();

            foreach (string row in _tempdata)
            {
                var match = regex.Match(row);

                if (match.Success)
                {
                    humidities.Add(int.Parse(match.Groups["humidity"].Value));
                }
            }

            return humidities.Average();
        }
        public List<string> DryToHumidDay(string location)
        {
            var dateAndHumidity = BuildBaseDictionary(location, "humidity");

            var avgHumidityPerDate = BuildAverageDictionary(dateAndHumidity);

            List<string> result = avgHumidityPerDate.OrderBy(d => d.Value).Select(d => $"Date: {d.Key} average humidity: {d.Value:F2}%").ToList();

            return result;
        }


        // Mold
        public List<string> LeastToHighestMoldRisk(string location)
        {
            var baseDict = BuildBaseDictionary(location, "moldrisk");

            var riskDict = BuildAverageDictionary(baseDict);

            List<string> result = riskDict.OrderBy(d => d.Value).Select(d => $"Date: {d.Key} mold risk: {d.Value:F2}%").ToList();

            return result;
        }


        // Meterological information
        public string MeterologicalSeason(SeasonTemperature temp)
        {

            BuildDataForTextFile("temp");
            Console.ReadKey();

            var tempDict = BuildBaseDictionary("Ute", "temp");

            var avgTempDict = BuildAverageDictionary(tempDict);

            DateTime date = new DateTime(2016, 08, 14);

            string result = "";

            bool success = false;

            for (int i = 0; i < avgTempDict.Count - 4; i++)
            {
                if (DateTime.Parse(avgTempDict.ElementAt(i).Key) < date || avgTempDict.ElementAt(i).Value > (int)temp)
                {
                    continue;
                }

                for (int j = i; j < i + 4; j++)
                {
                    if (avgTempDict.ElementAt(j).Value > (int)temp)
                    {
                        break;
                    }
                    success = true;
                }

                if (!success) continue;

                result = avgTempDict.ElementAt(i + 4).Key;
                break;
            }

            return result;
        }


        //Class helpers
        private Dictionary<string, double> BuildAverageDictionary(Dictionary<string, List<double>> dict)
        {
            var avgWeatherInfoPerDate = new Dictionary<string, double>();

            for (int i = 0; i < dict.Count; i++)
            {
                avgWeatherInfoPerDate.Add(dict.ElementAt(i).Key, dict.ElementAt(i).Value.Average());
            }

            return avgWeatherInfoPerDate;
        }


        public List<string> BuildDataForTextFile(string valueGroup)
        {
            var dict = BuildBaseDictionary("Inne", valueGroup);
            var dict2 = BuildBaseDictionary("Ute", valueGroup);

            var monthAverages = dict
                .GroupBy(m => m.Key.Substring(5, 2))
                .ToDictionary(g => g.Key, g => g.SelectMany(kv => kv.Value).Average());
            var monthAverages2 = dict2
                .GroupBy(m => m.Key.Substring(5, 2))
                .ToDictionary(g => g.Key, g => g.SelectMany(kv => kv.Value).Average());

            string value = valueGroup switch
            {
                "temp" => " degrees",
                "humidity" => "%",
                "moldrisk" => "% moldrisk",
                _ => throw new NotImplementedException()
            };

            List<string> list = new();
            list.Add("Inne");
            foreach (var kv in monthAverages)
            {
                list.Add($"\t{kv.Key}: {kv.Value:F2}{value}");
            }
            list.Add("Ute");
            foreach (var kv in monthAverages2)
            {
                list.Add($"\t{kv.Key}: {kv.Value:F2}{value}");
            }
            return list;
        }


        private Dictionary<string, List<double>> BuildBaseDictionary(string location, string valueGroup)
        {
            var regex = new Regex($@"(?<date>\d{{4}}-\d{{2}}-\d{{2}}).(?<time>\d{{2}}\:\d{{2}}\:\d{{2}}).(?<location>{location}).(?<temp>-?\d*\.\d*).(?<humidity>\d{{1,2}})");
            var dateAndValue = new Dictionary<string, List<double>>();

            foreach (string row in _tempdata)
            {
                var match = regex.Match(row);

                if (match.Success)
                {
                    string date = match.Groups["date"].Value;
                    double value = valueGroup == "moldrisk"
                        ? MoldHelpers.MoldRisk(double.Parse(match.Groups["temp"].Value.Replace(".", ",")), double.Parse(match.Groups["humidity"].Value.Replace(".", ",")))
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
            }

            return dateAndValue;
        }
    }
}
