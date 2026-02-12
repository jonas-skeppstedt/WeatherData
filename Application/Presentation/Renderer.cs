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
            Console.Clear();

            Console.WriteLine(result);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress any key to continue..");
            Console.ResetColor();

            Console.ReadKey(true);
        }
        public void RenderResult(List<string> result)
        {
            Console.Clear();

            foreach (var row in result)
            {
                Console.WriteLine(row);
            }
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress any key to continue..");
            Console.ResetColor();

            Console.ReadKey(true);
        }

    }
}
