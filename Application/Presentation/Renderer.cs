using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherData.Application.Presentation
{
    internal class Renderer
    {
        public int RenderMenu<T>(string menuHeader) where T : Enum
        {
            var mainMenuAlternatives = Enum.GetNames(typeof(T))
                .Select((e, index) => $"{index + 1}. {e.Replace('_', ' ')}")
                .ToList();

            bool selected = false;
            int selection = 0;
            ClearConsoleFull();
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

        public string RenderPrompt(string prompt)
        {
            ClearConsoleFull();
            Console.Write(prompt);

            Console.CursorVisible = true;
            string input = Console.ReadLine();
            Console.CursorVisible = false;

            return input;
        }

        public void RenderResult(string result)
        {
            ClearConsoleFull();

            Console.WriteLine(result);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress any key to continue..");
            Console.ResetColor();

            Console.ReadKey(true);
        }

        public void RenderResult(List<string> result)
        {
            ClearConsoleFull();

            foreach (var row in result)
            {
                Console.WriteLine(row);
            }
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress any key to continue..");
            Console.ResetColor();

            Console.ReadKey(true);
        }

        private void ClearConsoleFull()
        {
            Console.Clear();
            Console.Write("\u001b[3J\u001b[H\u001b[2J");
          
        }
    }
}
