using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Application.Interfaces;
using WeatherData.Application.Menu;
using WeatherData.Application.Presentation;
using WeatherData.Enums;

namespace WeatherData.Application.Core
{
    internal class MenuManager
    {
        private readonly Renderer _renderer;
        private Dictionary<MenuType, IMenu> _menus = new Dictionary<MenuType, IMenu>();
        private Stack<MenuType> _stack = new Stack<MenuType>();
        public string overviewMenuAlternative = "";

        public MenuManager(Renderer renderer)
        {
            _renderer = renderer;
        }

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
                    case MenuState.None:
                    case MenuState.Navigate: continue;
                    case MenuState.Back: _stack.Pop(); break;
                    case MenuState.Quit: _stack.Clear(); break;
                }
            }
        }

        public int RenderMenu<T>(string menuHeader) where T : Enum
        {
            return _renderer.RenderMenu<T>(menuHeader);
        }

        public string RenderPromt(string promt)
        {
            return _renderer.RenderPromt(promt);
        }

        public void RenderResult(string result)
        {
            _renderer.RenderResult(result);
        }

        public void RenderResult(List<string> package)
        {
            foreach (var row in package)
            {
                _renderer.RenderResult(row);
            }
        }
    }
}
