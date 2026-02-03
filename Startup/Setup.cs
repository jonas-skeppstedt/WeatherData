using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherData.Startup
{
    internal class Setup
    {
        public static void Configure()
        {
            ConfigureConsole();
        }

        private static void ConfigureConsole()
        {
            Console.CursorVisible = false;
        }
    }
}
