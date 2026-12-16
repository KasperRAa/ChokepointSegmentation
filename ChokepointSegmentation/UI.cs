using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChokepointSegmentation
{
    internal static class UI
    {
        private static HashSet<ConsoleKey> _optionKeys = new HashSet<ConsoleKey>() {
            ConsoleKey.D0, ConsoleKey.D1, ConsoleKey.D2,
            ConsoleKey.D3, ConsoleKey.D4, ConsoleKey.D5,
            ConsoleKey.D6, ConsoleKey.D7, ConsoleKey.D8,
            ConsoleKey.D9
        };
        public static T GetFromList<T>(string txt, params List<T> options)
        {
            if (options.Count > 10) throw new ArgumentException($"{nameof(options)} may not have more than 10 values");

            Console.WriteLine($"{txt}\nPlease choose from the following options:");
            int n = 0;
            foreach (var item in options)
            {
                Console.WriteLine($"\t#{n}: {options[n++]}");
            }

            while (true)
            {
                var key = Console.ReadKey(true);

                int value = key.KeyChar - '0';
                if (_optionKeys.Contains(key.Key) && value < options.Count)
                {
                    Console.Clear();
                    return options[value];
                }
            }
        }

        public static bool Confirm(string text)
        {
            Console.WriteLine(text + " | (Y/N)");
            while (true)
            {
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.Y || key == ConsoleKey.N)
                {
                    return key == ConsoleKey.Y;
                }
            }
        }
    }
}
