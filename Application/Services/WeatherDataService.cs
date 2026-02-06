using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherData.Application.Services
{
    internal class WeatherDataService
    {
        private List<string> _tempdata;

        public WeatherDataService()
        {
            _tempdata = Helpers.FileReader.ReadLines(Path.Combine(AppContext.BaseDirectory, "Resources", "tempdata.txt"));
        }

        public string AvgTempAndHumidityOutside()
        {
            return _tempdata[0]; // Placeholder
        }
        public void HotToColdestDayOutside()
        {

        }
        public void DryToHumidDayOutside()
        {

        }
        public void LeastToHighestMoldRisk()
        {

        }
        public void MeterologicalAutumn()
        {

        }
        public void MeterologicalWinter()
        {

        }
        public void AvgTempInside()
        {

        }
        public void HotToColdestDayInside()
        {

        }
        public void DryToMostHumidityInside()
        {

        }
        public void LeastToMostRiskOfMold()
        {

        }
        public void AvgTemperatureDay()
        {

        }
        public void AvgHumidityDay()
        {

        }
        
    }
}
