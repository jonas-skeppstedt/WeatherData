using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WeatherData.Application.Interfaces;
using WeatherData.Application.Presentation;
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

        protected bool IsMenuStateBack(int selection) => (int)MenuState.Back == selection;
        protected int RenderMenuAndHandleInput<T>(string menuHeader) where T : Enum
        {
            var menuAlternatives = Enum.GetNames(typeof(T))
                .Select((e, index) => $"{index + 1}. {e.Replace('_', ' ')}")
                .ToList();

            var renderItem = RenderItem.MenuType(menuAlternatives, menuHeader);

            bool selected = false;

            while (!selected)
            {
                _menuManager.Render(renderItem);

                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow: if (renderItem.Selection > 0) renderItem.Selection--; break;
                    case ConsoleKey.DownArrow: if (renderItem.Selection < menuAlternatives.Count - 1) renderItem.Selection++; break;
                    case ConsoleKey.Enter: selected = true; break;
                    case ConsoleKey.Escape: return (int)MenuState.Back;
                }
            }

            return renderItem.Selection;
        }
        protected (bool isValidDate, string? date, string? errorMessage) ReadDateInputAndValidate()
        {
            var regex = new Regex(@"^\d{4}-\d{2}-\d{2}$"); // Needs finetuning

            Console.CursorVisible = true;
            string date = Console.ReadLine();
            Console.CursorVisible = false;

            if (string.IsNullOrEmpty(date) || !regex.Match(date).Success)
            {
                return (false, null, "Invalid input");
            }

            return (true, date, null);
        }
    }
}
