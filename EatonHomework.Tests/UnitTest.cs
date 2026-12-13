using EatonHomework.App;

using Microsoft.Extensions.Logging;

namespace EatonHomework.Tests
{
    [TestFixture]
    public class UnitTests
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
            var parsedLines = parser.ParseLines(lines).GetItems().Select(i => i.Value).ToList();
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
            var parsedLines = parser.ParseLines(lines).GetItems().Select(i => i.Value).ToList();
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
            var line = "└── Item: Cookies";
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
            var line = "└── NoItem: Cookies";
            var success = parser.TryParseItem([line], 0, 0, null, out Node? item);
            Assert.That(success, Is.False);
        }

        [Test]
        public void TwoItemsUnderSameParent_ReturnsBothItemsWithSameParent()
        {
            var lines = new string[]
            {
                "+ Walk to the end of the hall.",
                "└──+ Open the drawer.",
                "   ├── Item: Pen",
                "   └── Item: Pencil"
            };
            var tree = parser.ParseLines(lines);
            var drawer = tree.ChildNodes[0];
            Assert.Multiple(() =>
            {
                Assert.That(drawer.Value, Is.EqualTo("Open the drawer."));
                Assert.That(drawer.ChildNodes.Select(n => n.Value), Is.EqualTo(new[] { "Pen", "Pencil" }));
                Assert.That(drawer.ChildNodes.All(n => n.IsItem), Is.True);
                Assert.That(drawer.ChildNodes.All(n => n.Parent == "Open the drawer."), Is.True);
            });
        }

        [Test]
        public void ThreeItemsUnderSameParent_ReturnsAllItemsWithSameParent()
        {
            var lines = new string[]
            {
                "+ Walk to the end of the hall.",
                "└──+ Open the drawer.",
                "   ├── Item: Pen",
                "   ├── Item: Pencil",
                "   └── Item: Eraser"
            };
            var tree = parser.ParseLines(lines);
            var drawer = tree.ChildNodes[0];
            Assert.Multiple(() =>
            {
                Assert.That(drawer.Value, Is.EqualTo("Open the drawer."));
                Assert.That(drawer.ChildNodes.Select(n => n.Value), Is.EqualTo(new[] { "Pen", "Pencil", "Eraser" }));
                Assert.That(drawer.ChildNodes.All(n => n.IsItem), Is.True);
                Assert.That(drawer.ChildNodes.All(n => n.Parent == "Open the drawer."), Is.True);
            });
        }

    }
}
