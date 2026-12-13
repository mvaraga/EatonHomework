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

            var parser = new Parser(factory.CreateLogger<Parser>());
            var fileReader = new FileReader();
            var lines = fileReader.ReadFile("data/input.txt");
            var root = parser.ParseLines(lines);
            var items = root.GetItems();
            
            var sortedItems = parser.SortItems(items);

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

                    while (selectedItem.ParentNode != null)
                    {
                        selectedItem = selectedItem.ParentNode;
                        Console.WriteLine($"{selectedItem.Value}");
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
