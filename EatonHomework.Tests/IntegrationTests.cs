using EatonHomework.App;

using Microsoft.Extensions.Logging;

namespace EatonHomework.Tests
{
    [TestFixture]
    public class IntegrationTests
    {
        private ItemCatalog catalog;
        private ILoggerFactory loggerFactory;


        [SetUp]
        public void Setup()
        {
            loggerFactory = LoggerFactory.Create(builder => builder
                .AddSimpleConsole()
                .SetMinimumLevel(LogLevel.Information));
            catalog = new ItemCatalog(new Parser(loggerFactory.CreateLogger<Parser>()));
        }

        [TearDown]
        public void TearDown()
        {
            loggerFactory.Dispose();
        }


        [Test]
        public void SmallDataset_ReturnsSortedItems()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "data", "Data.small.txt");
            catalog.LoadFile(path);
            var result = catalog.GetSortedItems();

            var expectedItems = new List<string> { "Coffee Mug", "Cookies", "Milk", "Mobile Phone", "Pencils" };

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.GreaterThan(0));
                Assert.That(result.Select(n => n.Value), Is.EqualTo(expectedItems));
            });
        }


        [Test]
        public void MediumDataset_ReturnsSortedItems()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "data", "Data.medium.txt");
            catalog.LoadFile(path);
            var result = catalog.GetSortedItems();

            var expectedItems = new List<string>
            {
                "Allen Wrench Set", "Envelope Pack", "Flashlight", "Granola Bars", "Notepad", "Orange Juice", "Shoe Box", "Travel Backpack", "Work Gloves"
            };

            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Count, Is.GreaterThan(0));
                Assert.That(result.Select(n => n.Value), Is.EqualTo(expectedItems));
            });
        }


        [TestCase("Granola Bars", new[]
        {
            "Enter the building lobby.", "Go to the west hallway.", "Enter the kitchen.",
            "Open the pantry.", "Granola Bars"
        })]
        [TestCase("Orange Juice", new[]
        {
            "Enter the building lobby.", "Go to the west hallway.", "Enter the kitchen.",
            "Open the fridge.", "Orange Juice"
        })]
        [TestCase("Notepad", new[]
        {
            "Enter the building lobby.", "Go to the west hallway.", "Enter the office.",
            "Open the top desk drawer.", "Notepad"
        })]
        [TestCase("Envelope Pack", new[]
        {
            "Enter the building lobby.", "Go to the west hallway.", "Enter the office.",
            "Check the filing cabinet.", "Envelope Pack"
        })]
        [TestCase("Travel Backpack", new[]
        {
            "Enter the building lobby.", "Go to the east hallway.", "Enter the bedroom.",
            "Open the closet.", "Travel Backpack"
        })]
        [TestCase("Shoe Box", new[]
        {
            "Enter the building lobby.", "Go to the east hallway.", "Enter the bedroom.",
            "Check under the bed.", "Shoe Box"
        })]
        [TestCase("Allen Wrench Set", new[]
        {
            "Enter the building lobby.", "Go to the east hallway.", "Enter the utility room.",
            "Open the tool chest.", "Inspect the upper tray.", "Allen Wrench Set"
        })]
        [TestCase("Work Gloves", new[]
        {
            "Enter the building lobby.", "Go to the east hallway.", "Enter the utility room.",
            "Open the tool chest.", "Inspect the lower drawer.", "Work Gloves"
        })]
        [TestCase("Flashlight", new[]
        {
            "Enter the building lobby.", "Go to the east hallway.", "Enter the utility room.",
            "Check the wall shelf.", "Flashlight"
        })]
        public void MediumDataset_ItemPath_GoesFromRootToItem(string itemName, string[] expectedPath)
        {
            catalog.LoadFile("data/Data.medium.txt");

            var item = catalog.GetSortedItems().Single(i => i.Value == itemName);

            Assert.That(catalog.GetItemPath(item), Is.EqualTo(expectedPath));
        }


        [TestCase("Cookies", new[]
        {
            "Walk to the end of the hall.", "Turn left.", "Go through the first door on the right.",
            "Open the cabinet on the left.", "Cookies"
        })]
        [TestCase("Coffee Mug", new[]
        {
            "Walk to the end of the hall.", "Turn left.", "Go through the first door on the right.",
            "Open the cabinet above the sink.", "Coffee Mug"
        })]
        [TestCase("Milk", new[]
        {
            "Walk to the end of the hall.", "Turn left.", "Go through the first door on the right.",
            "Open the refridgerator.", "Milk"
        })]
        [TestCase("Mobile Phone", new[]
        {
            "Walk to the end of the hall.", "Turn right.", "Go through the door at the end of the hall.",
            "Look on top of the desk.", "Mobile Phone"
        })]
        [TestCase("Pencils", new[]
        {
            "Walk to the end of the hall.", "Turn right.", "Go through the door at the end of the hall.",
            "Open the desk drawer.", "Pencils"
        })]
        public void SmallDataset_ItemPath_GoesFromRootToItem(string itemName, string[] expectedPath)
        {
            catalog.LoadFile("data/Data.small.txt");

            var item = catalog.GetSortedItems().Single(i => i.Value == itemName);

            Assert.That(catalog.GetItemPath(item), Is.EqualTo(expectedPath));
        }
    }
}
