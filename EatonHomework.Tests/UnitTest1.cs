using EatonHomework.App;

using Microsoft.Extensions.Logging;

using System.Text.Json;

namespace EatonHomework.Tests
{
    [TestFixture]
    public class Tests
    {
        private Parser parser;

        [SetUp]
        public void Setup()
        {
            using var factory =
                LoggerFactory.Create(builder =>
                builder.AddSimpleConsole(options =>
                {
                    options.TimestampFormat = "HH:mm:ss ";
                })
                .SetMinimumLevel(LogLevel.Information));

            parser = new Parser(factory.CreateLogger<Parser>());
        }

        [Test]
        public void SmallDataFile_CanBeRead()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "data", "Data.small.txt");
            var lines = File.ReadAllLines(path);

            Assert.That(lines, Is.Not.Empty);
        }

        [Test]
        public void MediumDataFile_CanBeRead()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "data", "Data.medium.txt");
            var lines = File.ReadAllLines(path);
            Assert.That(lines, Is.Not.Empty);
        }

        [Test]
        public void SmallDataFile_ReturnsListOfItems()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "data", "Data.small.txt");
            var lines = File.ReadAllLines(path);
            var parsedLines = parser.GetItems(lines);
            Assert.Multiple(() =>
            {
                Assert.That(parsedLines, Is.Not.Empty);
                Assert.That(parsedLines.Count, Is.EqualTo(5));
                Assert.That(parsedLines[0], Is.EqualTo("Cookies"));
                Assert.That(parsedLines[1], Is.EqualTo("Coffee Mug"));
                Assert.That(parsedLines[2], Is.EqualTo("Milk"));
                Assert.That(parsedLines[3], Is.EqualTo("Mobile Phone"));
                Assert.That(parsedLines[4], Is.EqualTo("Pencils"));
            });
        }

        [Test]
        public void MediumDataFile_ReturnsListOfItems()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "data", "Data.medium.txt");
            var lines = File.ReadAllLines(path);
            var parsedLines = parser.GetItems(lines);
            Assert.Multiple(() =>
            {
                Assert.That(parsedLines, Is.Not.Empty);
                Assert.That(parsedLines.Count, Is.EqualTo(9));
                Assert.That(parsedLines[0], Is.EqualTo("Granola Bars"));
                Assert.That(parsedLines[1], Is.EqualTo("Orange Juice"));
                Assert.That(parsedLines[2], Is.EqualTo("Notepad"));
                Assert.That(parsedLines[3], Is.EqualTo("Envelope Pack"));
                Assert.That(parsedLines[4], Is.EqualTo("Travel Backpack"));
                Assert.That(parsedLines[5], Is.EqualTo("Shoe Box"));
                Assert.That(parsedLines[6], Is.EqualTo("Allen Wrench Set"));
                Assert.That(parsedLines[7], Is.EqualTo("Work Gloves"));
                Assert.That(parsedLines[8], Is.EqualTo("Flashlight"));
            });
        }

        [Test]
        public void SortedItems_ReturnsItemsInAlphabeticalOrder()
        {
            var items = new List<Node>
            {
                new() { Value = "Zebra",  IsItem = true, ChildNodes = [] },
                new() { Value = "Apple",  IsItem = true, ChildNodes = [] },
                new() { Value = "Banana", IsItem = true, ChildNodes = [] }
            };
            var sortedItems = parser.SortItems(items);
            Assert.Multiple(() =>
            {
                Assert.That(sortedItems[0].Value, Is.EqualTo("Apple"));
                Assert.That(sortedItems[1].Value, Is.EqualTo("Banana"));
                Assert.That(sortedItems[2].Value, Is.EqualTo("Zebra"));
            });
        }

        [Test]
        public void SortedItems_ReturnsitemsInAlphabeticalOrder2()
        {
            var items = new List<Node>
            {
                new() { Value = "Cookies", IsItem = true, ChildNodes = [] },
                new() { Value = "Coffee Mug", IsItem = true, ChildNodes = [] },
                new() { Value = "Milk", IsItem = true, ChildNodes = [] },
                new() { Value = "Mobile Phone", IsItem = true, ChildNodes = [] },
                new() { Value = "Pencils", IsItem = true, ChildNodes = [] }
            };

            var sortedItems = parser.SortItems(items);
            Assert.Multiple(() =>
            {
                Assert.That(sortedItems[0].Value, Is.EqualTo("Coffee Mug"));
                Assert.That(sortedItems[1].Value, Is.EqualTo("Cookies"));
                Assert.That(sortedItems[2].Value, Is.EqualTo("Milk"));
                Assert.That(sortedItems[3].Value, Is.EqualTo("Mobile Phone"));
                Assert.That(sortedItems[4].Value, Is.EqualTo("Pencils"));
            });
        }

        [Test]
        public void SortedItems_ReturnsitemsInAlphabeticalOrder3()
        {
            var items = new List<Node>
            {
                new() { Value = "Granola Bars", IsItem = true, ChildNodes = [] },
                new() { Value = "Orange Juice", IsItem = true, ChildNodes = [] },
                new() { Value = "Notepad", IsItem = true, ChildNodes = [] },
                new() { Value = "Envelope Pack", IsItem = true, ChildNodes = [] },
                new() { Value = "Travel Backpack", IsItem = true, ChildNodes = [] },
                new() { Value = "Shoe Box", IsItem = true, ChildNodes = [] },
                new() { Value = "Allen Wrench Set", IsItem = true, ChildNodes = [] },
                new() { Value = "Work Gloves", IsItem = true, ChildNodes = [] },
                new() { Value = "Flashlight", IsItem = true, ChildNodes = [] }
            };
            var sortedItems = parser.SortItems(items);
            Assert.Multiple(() =>
            {
                Assert.That(sortedItems[0].Value, Is.EqualTo("Allen Wrench Set"));
                Assert.That(sortedItems[1].Value, Is.EqualTo("Envelope Pack"));
                Assert.That(sortedItems[2].Value, Is.EqualTo("Flashlight"));
                Assert.That(sortedItems[3].Value, Is.EqualTo("Granola Bars"));
                Assert.That(sortedItems[4].Value, Is.EqualTo("Notepad"));
                Assert.That(sortedItems[5].Value, Is.EqualTo("Orange Juice"));
                Assert.That(sortedItems[6].Value, Is.EqualTo("Shoe Box"));
                Assert.That(sortedItems[7].Value, Is.EqualTo("Travel Backpack"));
                Assert.That(sortedItems[8].Value, Is.EqualTo("Work Gloves"));
            });
        }

        [Test]
        public void OneLevelOfNesting_ReturnsItemAndParent()
        {
            var lines = new string[]
            {
                "+ Open the cabinet on the left.",
                "└── Item: Cookies"
            };
            var tree = parser.ParseLines(lines);
            Assert.Multiple(() =>
            {
                Assert.That(tree, Is.Not.Null);
                Assert.That(tree.Value, Is.EqualTo("Open the cabinet on the left."));
                Assert.That(tree.Parent, Is.Null);
                Assert.That(tree.ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].IsItem, Is.True);
                Assert.That(tree.ChildNodes[0].Value, Is.EqualTo("Cookies"));
                Assert.That(tree.ChildNodes[0].Parent, Is.EqualTo("Open the cabinet on the left."));
            });
        }

        [TestCase(
             "+ Go through the first door on the right.",
             "└──+ Open the cabinet on the left.",
             "   └── Item: Cookies",
            Description = "Two levels of nesting with a child node")]
        public void TwoLevelsOfNesting_ReturnsItemAndParent(params string[] lines)
        {
            var tree = parser.ParseLines(lines);
            Assert.Multiple(() =>
            {
                Assert.That(tree, Is.Not.Null);
                Assert.That(tree.Value, Is.EqualTo("Go through the first door on the right."));
                Assert.That(tree.Parent, Is.Null);
                Assert.That(tree.ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].Value, Is.EqualTo("Open the cabinet on the left."));
                Assert.That(tree.ChildNodes[0].Parent, Is.EqualTo("Go through the first door on the right."));
                Assert.That(tree.ChildNodes[0].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].IsItem, Is.True);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].Value, Is.EqualTo("Cookies"));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].Parent, Is.EqualTo("Open the cabinet on the left."));
            });
        }

        [Test]
        public void TwoLevelsOfNesting_MultipleChildren_ReturnsItemsAndParents()
        {
            var lines = new string[]
            {
                 "+ Go through the first door on the right.",
                 "├──+ Open the cabinet on the left.",
                 "|  └── Item: Cookies",
                 "└──+ Open the cabinet on the right.",
                 "   └── Item: Milk",
            };
            var tree = parser.ParseLines(lines);
            Assert.Multiple(() =>
            {
                Assert.That(tree, Is.Not.Null);
                Assert.That(tree.Value, Is.EqualTo("Go through the first door on the right."));
                Assert.That(tree.ChildNodes.Count, Is.EqualTo(2));
                Assert.That(tree.ChildNodes[0].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].Value, Is.EqualTo("Open the cabinet on the left."));
                Assert.That(tree.ChildNodes[0].Parent, Is.EqualTo(tree.Value));
                Assert.That(tree.ChildNodes[0].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].IsItem, Is.True);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].Value, Is.EqualTo("Cookies"));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].Parent, Is.EqualTo("Open the cabinet on the left."));
                Assert.That(tree.ChildNodes[1].Value, Is.EqualTo("Open the cabinet on the right."));
                Assert.That(tree.ChildNodes[1].Parent, Is.EqualTo(tree.Value));
                Assert.That(tree.ChildNodes[1].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[1].ChildNodes[0].IsItem, Is.True);
                Assert.That(tree.ChildNodes[1].ChildNodes[0].Value, Is.EqualTo("Milk"));
                Assert.That(tree.ChildNodes[1].ChildNodes[0].Parent, Is.EqualTo("Open the cabinet on the right."));
            });
        }

        [Test]
        public void MoreLevelsOfNesting_ReturnsItemAndParent()
        {
            var lines = new string[]
            {
                "+ Walk to the end of the hall.",
                "└──+ Turn left.",
                "   └──+ Go through the first door on the right.",
                "      └──+ Open the cabinet on the left.",
                "         └── Item: Cookies"
            };
            var tree = parser.ParseLines(lines);
            Assert.Multiple(() =>
            {
                Assert.That(tree, Is.Not.Null);
                Assert.That(tree.Value, Is.EqualTo("Walk to the end of the hall."));
                Assert.That(tree.Parent, Is.Null);
                Assert.That(tree.ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].Value, Is.EqualTo("Turn left."));
                Assert.That(tree.ChildNodes[0].Parent, Is.EqualTo("Walk to the end of the hall."));
                Assert.That(tree.ChildNodes[0].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].Value, Is.EqualTo("Go through the first door on the right."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].Parent, Is.EqualTo("Turn left."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].Value, Is.EqualTo("Open the cabinet on the left."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].Parent, Is.EqualTo("Go through the first door on the right."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].ChildNodes[0].IsItem, Is.True);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].ChildNodes[0].Value, Is.EqualTo("Cookies"));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].ChildNodes[0].Parent, Is.EqualTo("Open the cabinet on the left."));
            });
        }


        [Test]
        public void MoreLevelsOfNestingWithMultipleItems_ReturnsItemAndParent()
        {
            var lines = new string[]
            {
                "+ Walk to the end of the hall.",
                "└──+ Turn left.",
                "   └──+ Go through the first door on the right.",
                "      ├──+ Open the cabinet on the left.",
                "      |  └── Item: Cookies",
                "      ├──+ Open the cabinet above the sink.",
                "      |  └── Item: Coffee Mug",
                "      └──+ Open the refridgerator.",
                "         └── Item: Milk"
            };
            var tree = parser.ParseLines(lines);
            Assert.Multiple(() =>
            {
                Assert.That(tree, Is.Not.Null);
                Assert.That(tree.Value, Is.EqualTo("Walk to the end of the hall."));
                Assert.That(tree.Parent, Is.Null);
                Assert.That(tree.ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].Value, Is.EqualTo("Turn left."));
                Assert.That(tree.ChildNodes[0].Parent, Is.EqualTo("Walk to the end of the hall."));
                Assert.That(tree.ChildNodes[0].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].Value, Is.EqualTo("Go through the first door on the right."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].Parent, Is.EqualTo("Turn left."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes.Count, Is.EqualTo(3));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].Value, Is.EqualTo("Open the cabinet on the left."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].Parent, Is.EqualTo("Go through the first door on the right."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].ChildNodes[0].IsItem, Is.True);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].ChildNodes[0].Value, Is.EqualTo("Cookies"));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[0].ChildNodes[0].Parent, Is.EqualTo("Open the cabinet on the left."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[1].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[1].Value, Is.EqualTo("Open the cabinet above the sink."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[1].Parent, Is.EqualTo("Go through the first door on the right."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[1].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[1].ChildNodes[0].IsItem, Is.True);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[1].ChildNodes[0].Value, Is.EqualTo("Coffee Mug"));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[1].ChildNodes[0].Parent, Is.EqualTo("Open the cabinet above the sink."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[2].IsItem, Is.False);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[2].Value, Is.EqualTo("Open the refridgerator."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[2].Parent, Is.EqualTo("Go through the first door on the right."));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[2].ChildNodes.Count, Is.EqualTo(1));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[2].ChildNodes[0].IsItem, Is.True);
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[2].ChildNodes[0].Value, Is.EqualTo("Milk"));
                Assert.That(tree.ChildNodes[0].ChildNodes[0].ChildNodes[2].ChildNodes[0].Parent, Is.EqualTo("Open the refridgerator."));
            });
        }


        [Test]
        public void ParseItem_JustItem_ReturnsItem()
        {
            var line = "─ Item: Cookies";
            var success = parser.TryParseItem([line], 0, 0, null, out Node? tree);
            Assert.That(success, Is.True);
            Assert.Multiple(() =>
            {
                Assert.That(tree!.Value, Is.EqualTo("Cookies"));
                Assert.That(tree!.IsItem, Is.True);
                Assert.That(tree!.ChildNodes.Count, Is.EqualTo(0));
            });
        }

        [Test]
        public void NoItem_ReturnsDefault()
        {
            var line = "─ NoItem: Cookies";
            var success = parser.TryParseItem([line], 0, 0, null, out Node? item);
            Assert.That(success, Is.False);
        }

    }
}
