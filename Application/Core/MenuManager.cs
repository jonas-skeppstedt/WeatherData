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
        public ReadOrWriteMenuOption? ReadOrWriteMenuOption { get; set; }

        public MenuManager(Renderer renderer)
        {
            _renderer = renderer;
        }

        public void SetMenu(IMenu menu)
        {
            _menus.Add(menu.Type, menu);
        }

        public async Task RunAsync()
        {
            _stack.Push(MenuType.MainMenu);

            while (_stack.Count > 0)
            {
                Console.Clear();

                var currentMenu = _stack.Peek();
                var menuState = await _menus[currentMenu].ShowAsync();

                switch (menuState)
                {
                    case MenuState.None:
                    case MenuState.Navigate: continue;
                    case MenuState.Back: _stack.Pop(); break;
                    case MenuState.Quit: _stack.Clear(); break;
                }
            }
        }
        public MenuState NavigateTo(MenuType menu)
        {
            _stack.Push(menu);
            return MenuState.Navigate;
        }

        public void Render(RenderItem renderItem) => _renderer.Render(renderItem);

    }
}
