using System.Diagnostics.CodeAnalysis;

namespace EatonHomework.App
{
    internal class Parser
    {
        public List<string> GetItems(string[] lines)
        {
            var parsedLines = new List<string>();
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    var minusIndex = line.IndexOf("─ Item: ");
                    if (minusIndex >= 0)
                    {
                        parsedLines.Add(line.Substring(minusIndex + 8).Trim());
                    }
                }
            }
            return parsedLines;
        }


        public List<string> SortItems(List<string> items)
        {
            var sortedItems = new List<string>(items);
            sortedItems.Sort();
            return sortedItems;
        }


        public Node ParseLines(string[] lines)
        {
            if (lines == null || lines.Length == 0)
            {
                throw new ArgumentException("Input lines cannot be null or empty.");
            }

            int startIndex = 0;
            var line = lines[0];

            var nextLines = lines.Skip(1).ToArray();

            if (string.IsNullOrWhiteSpace(line))
            {
                throw new ArgumentException("Input line cannot be null or empty.");
            }

            // Check for the presence of "+ " in the line
            if (TryParseParent(line, nextLines, startIndex, out Node? parsedParent))
            {
                return parsedParent;
            }

            if (TryParseItem(line, startIndex, out Node? parsedItem))
            {
                return parsedItem;
            }

            return new Node() { Value = "Root", IsItem = false, ChildNodes = new List<Node>() };
        }

        private bool TryParseParent(string line, string[]? nextLines, int startIndex, [NotNullWhen(true)] out Node? parent)
        {
            parent = null;
            var plusIndex = line.IndexOf("+ ", startIndex);
            if (plusIndex >= 0)
            {
                var node = new Node
                {
                    Value = line.Substring(plusIndex + 2).Trim(),
                    IsItem = false,
                    ChildNodes = nextLines is null ? new List<Node>() : new List<Node> { ProcessChildNode(nextLines, startIndex) }
                };
                parent = node;
                return true;
            }

            return false;
        }

        private Node ProcessChildNode(string[] lines, int startIndex)
        {
            var line = lines[0];
            var nextLines = lines.Skip(1).ToArray();

            if (line[0] == '├')
            {
                // parse subtree and then continue with the next sibling
            } else if (line[0] == '└')
            {
                if (TryParseParent(line, nextLines, startIndex + 3, out Node? parsedParent))
                {
                    return parsedParent;
                }

                if (TryParseItem(line, startIndex + 2, out Node? parsedItem))
                {
                    return parsedItem;
                }

                throw new ArgumentException("Failed to parse child node.");
            }
            throw new NotImplementedException("???");


        }

        public bool TryParseItem(string line, int startIndex, [NotNullWhen(true)]  out Node? item)
        {
            item = null;
            if (!string.IsNullOrWhiteSpace(line))
            {
                var minusIndex = line.IndexOf("─ Item: ");
                if (minusIndex >= 0)
                {
                    var node = new Node
                    {
                        Value = line.Substring(minusIndex + 8).Trim(),
                        IsItem = true,
                        ChildNodes = new List<Node>()
                    };
                    item = node;
                    return true;
                }
            }

            return false;
        }
    }
}
