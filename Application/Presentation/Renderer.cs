using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Enums;

namespace WeatherData.Application.Presentation
{
    internal class Renderer
    {
        public void Render(RenderItem renderItem)
        {
            Console.SetCursorPosition(0, 0);

            switch (renderItem.Type)
            {
                case RenderItemType.String: RenderString(renderItem.String!); break;
                case RenderItemType.List: RenderList(renderItem.List!); break;
                case RenderItemType.Menu: RenderMenu(renderItem.List!, renderItem.MenuHeader!, renderItem.Selection); break;
                case RenderItemType.Prompt: RenderPrompt(renderItem.String!); break;
                default: throw new NotImplementedException();
            }
        }
        
        private void ClearConsoleFull()
        {
            Console.Clear();
            Console.Write("\u001b[3J\u001b[H\u001b[2J");
        }
       
        private void RenderString(string s)
        {
            ClearConsoleFull();

            Console.WriteLine(s);

            ReadKeyToContinue();
        }
        private void RenderList(List<string> list)
        {
            ClearConsoleFull();

            foreach (var s in list)
            {
                Console.WriteLine(s);
            }

            ReadKeyToContinue();
        }
        private void RenderMenu(List<string> menuAlternatives, string menuHeader, int selection)
        {
            if (selection == 0)
                ClearConsoleFull();

            Console.WriteLine(menuHeader);

            for (int i = 0; i < menuAlternatives.Count; i++)
            {
                if (i == selection)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }

                Console.WriteLine(menuAlternatives[i]);
                Console.ResetColor();
            }
        }
        private void RenderPrompt(string prompt)
        {
            ClearConsoleFull();

            Console.Write(prompt);
        }

        private void ReadKeyToContinue()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress any key to continue..");
            Console.ResetColor();

            Console.ReadKey(true);
        }
    }
}
