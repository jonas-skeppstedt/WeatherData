using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Interfaces;
using WeatherData.Enums;

namespace WeatherData.Application.Core
{
    internal abstract class MenuBase : IMenu
    {
        public abstract MenuType Type { get; }

        public abstract MenuState Show();
    }
}
