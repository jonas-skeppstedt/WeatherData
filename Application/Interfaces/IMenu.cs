using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Enums;

namespace WeatherData.Application.Interfaces
{
    internal interface IMenu
    {
        MenuType Type { get; }
        Task <MenuState> ShowAsync();
    }
}
