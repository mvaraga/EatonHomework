using Microsoft.Extensions.Logging;

namespace EatonHomework.App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if(args.Length == 0)
            {
                Console.WriteLine("File not specified. Default file \"data/input.txt\" is used");
            }

            var filePath = args.Length > 0 ? args[0] : "data/input.txt";

            using var factory = LoggerFactory.Create(builder => builder
                .AddSimpleConsole()
                .SetMinimumLevel(LogLevel.Information));

            var catalog = new ItemCatalog(new Parser(factory.CreateLogger<Parser>()));
            try
            {
                catalog.LoadFile(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading file: {ex.Message}");
                return;
            }

            var sortedItems = catalog.GetSortedItems();

            Console.WriteLine("Available items:" + Environment.NewLine);
            for (int i = 0; i < sortedItems.Count; i++)
            {
                var item = sortedItems[i];
                Console.WriteLine($"[{i + 1}] - {item.Value}");
            }

            Console.WriteLine(Environment.NewLine + "What item would you like to search for?");
            var userInput = Console.ReadLine();
            Console.WriteLine();

            if (!int.TryParse(userInput, out int number))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
            }
            else if (number < 1 || number > sortedItems.Count)
            {
                Console.WriteLine($"Invalid selection. Please enter a number between 1 and {sortedItems.Count}.");
            }
            else
            {
                var selectedItem = sortedItems[number - 1];
                foreach (var pathPart in catalog.GetItemPath(selectedItem).SkipLast(1))
                {
                    Console.WriteLine(pathPart);
                }
            }
        }
    }
}
