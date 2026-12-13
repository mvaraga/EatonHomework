using Microsoft.Extensions.Logging;

namespace EatonHomework.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var factory = LoggerFactory.Create(builder => builder
                .AddSimpleConsole()
                .SetMinimumLevel(LogLevel.Information));

            var catalog = new ItemCatalog(new Parser(factory.CreateLogger<Parser>()));
            var fileReader = new FileReader();
            var lines = fileReader.ReadFile("data/input.txt");

            var sortedItems = catalog.GetSortedItems(lines);

            Console.WriteLine("Available items:\n");
            for (int i = 0; i < sortedItems.Count; i++)
            {
                var item = sortedItems[i];
                Console.WriteLine($"[{i + 1}] - {item.Value}");
            }

            Console.WriteLine("\nWhat item would you like to search for?\n");
            var key = Console.ReadKey();
            if (key.KeyChar >= '1' && key.KeyChar <= '9')
            {
                int index = key.KeyChar - '1';
                if (index < sortedItems.Count)
                {
                    var selectedItem = sortedItems[index];
                    Console.WriteLine($"\nYou selected: {selectedItem.Value}");

                    var path = catalog.GetItemPath(selectedItem).SkipLast(1);
                    foreach (var node in path)
                    {
                        Console.WriteLine($"{node}");
                    }
                }
                else
                {
                    Console.WriteLine("\nInvalid selection.");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input. Please enter a number between 1 and 9.");
            }

            Console.WriteLine("--------------------");
        }
    }
}
