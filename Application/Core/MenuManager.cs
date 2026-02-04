using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Interfaces;
using WeatherData.Application.Menu;
using WeatherData.Enums;

namespace WeatherData.Application.Core
{
    internal class MenuManager
    {
        private Dictionary<MenuType, IMenu> _menus = new Dictionary<MenuType, IMenu>();
        private Stack<MenuType> _stack = new Stack<MenuType>();

        public void SetMenu(IMenu menu)
        {
            _menus.Add(menu.Type, menu);
        }

        public MenuState NavigateTo(MenuType menu)
        {
            _stack.Push(menu);
            return MenuState.Navigate;
        }

        public void Run()
        {
            _stack.Push(MenuType.MainMenu);
            while (_stack.Count > 0)
            {
                Console.Clear();

                var currentMenu = _stack.Peek();
                var menuState = _menus[currentMenu].Show();

                switch (menuState)
                {
                    case MenuState.None: continue;
                    case MenuState.Back: _stack.Pop(); break;
                    case MenuState.Quit: Environment.Exit(0); break;
                }
            }
        }
    }
}
