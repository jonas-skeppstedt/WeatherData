using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherData.Enums;

namespace WeatherData.Application.Presentation
{
    internal sealed class RenderItem
    {
        public RenderItemType Type { get; init; }
        public string? String { get; init; }
        public List<string>? List { get; init; }
        public string? MenuHeader { get; init; }
        public int Selection { get; set; }
        public bool IsPrompt { get; init; }

        private RenderItem()
        {
            
        }

        public static RenderItem StringType(string s)
        {
            return new RenderItem()
            {
                Type = RenderItemType.String,
                String = s,
            };
        }
        public static RenderItem ListType(List<string> list)
        {
            return new RenderItem()
            {
                Type = RenderItemType.List,
                List = list,
            };
        }
        public static RenderItem MenuType(List<string> list, string menuHeader)
        {
            return new RenderItem()
            {
                Type = RenderItemType.Menu,
                List = list,
                MenuHeader = menuHeader,
            };
        }
        public static RenderItem PromptType(string prompt)
        {
            return new RenderItem()
            {
                Type = RenderItemType.Prompt,
                String = prompt,
                IsPrompt = true,
            };
        }
    }
}
