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
        public MenuManager _menuManager { get; set; }
        protected MenuBase(MenuManager menuManager)
        {
            _menuManager = menuManager;
        }

        public abstract MenuType Type { get; }

        public abstract MenuState Show();
    }
}
