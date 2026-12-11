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

            int columnStartIndex = 0;
            int currentLineIndex = 0;
            var line = lines[0];

            if (string.IsNullOrWhiteSpace(line))
            {
                throw new ArgumentException("Input line cannot be null or empty.");
            }

            var nodes = ProcessChildNode(lines, columnStartIndex, currentLineIndex, out _);
            Console.WriteLine(nodes[0].ToString());

            return nodes[0];
        }

        private bool TryParseParent(string[] lines, int columnStartIndex, int currentLineIndex, [NotNullWhen(true)] out Node? parent, out int lastProcessedIndex)
        {
            lastProcessedIndex = currentLineIndex;
            var line = lines[currentLineIndex];
            parent = null;
            var plusIndex = line.IndexOf("+ ", columnStartIndex);
            if (plusIndex >= 0)
            {
                var value = line.Substring(plusIndex + 2).Trim();
                Console.WriteLine($"Parsing parent: {value}");

                var node = new Node
                {
                    Value = value,
                    IsItem = false,
                    ChildNodes = lines is null ? new List<Node>() : new List<Node>(ProcessChildNode(lines, columnStartIndex, currentLineIndex+1, out lastProcessedIndex))
                };
                parent = node;
                Console.WriteLine($"Parsed parent: {node.Value}");
                return true;
            }
            return false;
        }

        private Node[] ProcessChildNode(string[] lines, int columnStartIndex, int currentLineIndex, out int lastProcessedIndex)
        {
            lastProcessedIndex = currentLineIndex;
            if(currentLineIndex == 0) {
                if (TryParseParent(lines, columnStartIndex, currentLineIndex, out Node? parsedParent, out lastProcessedIndex))
                {
                    return new Node[] { parsedParent };
                }
                return [new Node() { Value = "Root", IsItem = false, ChildNodes = [] }];

            }

            var line = lines[currentLineIndex];

            if (line[columnStartIndex] == '├')
            {
                if (TryParseParent(lines, columnStartIndex + 3, currentLineIndex, out Node? parsedParent, out lastProcessedIndex))
                {
                    var firstParent = parsedParent;

                    return [firstParent, ..ProcessChildNode(lines, columnStartIndex, lastProcessedIndex+1, out lastProcessedIndex)];

                    //if (TryParseParent(lines, columnStartIndex + 2, lastProcessedIndex+1, out Node? parsedParent2, out lastProcessedIndex))
                    //{
                    //    return new Node[] { firstParent, parsedParent2 };
                    //}

                    //return new Node[] { parsedParent };
                }

                throw new NotImplementedException("├├├├├");
                //if (TryParseItem(line, columnStartIndex + 2, currentLineIndex, out Node? parsedItem))
                //{
                //    return [parsedItem];
                //}

                throw new ArgumentException("Failed to parse child node.");
                // parse subtree and then continue with the next sibling
            }
            else if (line[columnStartIndex] == '└')
            {
                if (TryParseParent(lines, columnStartIndex + 3, currentLineIndex, out Node? parsedParent, out lastProcessedIndex))
                {
                    return new Node[] { parsedParent };
                }

                if (TryParseItem(lines, columnStartIndex + 2, currentLineIndex, out Node? parsedItem))
                {
                    return new Node[] { parsedItem };
                }

                throw new ArgumentException("Failed to parse child node.");
            }
            else
            {
                throw new NotImplementedException("???");
            }

        }

        public bool TryParseItem(string[] lines, int columnStartIndex, int currentLineIndex, [NotNullWhen(true)] out Node? item)
        {
            item = null;
            var line = lines[currentLineIndex];
            if (!string.IsNullOrWhiteSpace(line))
            {
                var minusIndex = line.IndexOf("─ Item: ", columnStartIndex);
                if (minusIndex >= 0)
                {
                    var node = new Node
                    {
                        Value = line.Substring(minusIndex + 8).Trim(),
                        IsItem = true,  
                        ChildNodes = new List<Node>()
                    };
                    item = node;
                    Console.WriteLine($"Parsed item: {node.Value}");
                    return true;
                }
            }

            return false;
        }
    }
}
