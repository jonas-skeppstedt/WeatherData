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
        public string overviewMenuAlternative = "";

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
            var mainMenuAlternatives = Enum.GetNames(typeof(T))
                .Select((e, index) => $"{index + 1}. {e.Replace('_', ' ')}")
                .ToList();

            bool selected = false;
            int selection = 0;

            while (!selected)
            {
                Console.SetCursorPosition(0, 0);

                Console.WriteLine(menuHeader);

                for (int i = 0; i < mainMenuAlternatives.Count; i++)
                {
                    if (i == selection)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }

                    Console.WriteLine(mainMenuAlternatives[i]);
                    Console.ResetColor();
                }

                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow: if (selection > 0) selection--; break;
                    case ConsoleKey.DownArrow: if (selection < mainMenuAlternatives.Count - 1) selection++; break;
                    case ConsoleKey.Enter: selected = true; break;
                    case ConsoleKey.Escape: return -1;
                }
            }

            return selection;
        }

        public string RenderPromt(string promt)
        {
            Console.Clear();
            Console.Write(promt);

            Console.CursorVisible = true;
            string input = Console.ReadLine();
            Console.CursorVisible = false;

            return input;
        }

        public void RenderResult(string result)
        {
            Console.WriteLine(result);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress any key to continue..");
            Console.ResetColor();

            Console.ReadKey(true);
        }

    }
}
