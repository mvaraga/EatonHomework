using Microsoft.Extensions.Logging;

using System.Diagnostics.CodeAnalysis;

namespace EatonHomework.App
{
    internal class Parser
    {
        private readonly ILogger<Parser> logger;

        public Parser(ILogger<Parser> logger)
        {
            this.logger = logger;
        }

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

        public IReadOnlyList<Node> SortItems(IEnumerable<Node> items)
        {
            var sortedItems = new List<Node>(items);
            sortedItems.Sort((x, y) => string.Compare(x.Value, y.Value, StringComparison.OrdinalIgnoreCase));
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

            var nodes = ProcessChildNode(lines, columnStartIndex, currentLineIndex, null, out _);
            logger.LogDebug($"Parsed nodes: {string.Join(", ", nodes.Select(n => n.ToString()))}");

            return nodes[0];
        }

        private bool TryParseParent(string[] lines, int columnStartIndex, int currentLineIndex, Node? existingParentNode, [NotNullWhen(true)] out Node? parent, out int lastProcessedIndex)
        {
            lastProcessedIndex = currentLineIndex;
            var line = lines[currentLineIndex];
            parent = null;
            var plusIndex = line.IndexOf("+ ", columnStartIndex);
            if (plusIndex >= 0)
            {
                var value = line.Substring(plusIndex + 2).Trim();
                logger.LogDebug($"Parsing parent: {value}");

                var node = new Node
                {
                    Value = value,
                    IsItem = false,
                    ChildNodes = [],
                    ParentNode = existingParentNode
                };
                node.ChildNodes = lines is not null ? [.. ProcessChildNode(lines, columnStartIndex, currentLineIndex + 1, node, out lastProcessedIndex)] : new List<Node>();

                parent = node;
                logger.LogDebug($"Parsed parent: {node.Value}");
                return true;
            }
            return false;
        }

        private Node[] ProcessChildNode(string[] lines, int columnStartIndex, int currentLineIndex, Node? existingParentNode, out int lastProcessedIndex)
        {
            lastProcessedIndex = currentLineIndex;
            if (currentLineIndex == 0)
            {
                if (TryParseParent(lines, columnStartIndex, currentLineIndex, existingParentNode, out Node? parsedParent, out lastProcessedIndex))
                {
                    return new Node[] { parsedParent };
                }
                return [new Node() { Value = "Root", IsItem = false, ChildNodes = [] }];

            }

            var line = lines[currentLineIndex];

            if (line[columnStartIndex] == '├')
            {
                if (TryParseParent(lines, columnStartIndex + 3, currentLineIndex, existingParentNode, out Node? parsedParent, out lastProcessedIndex))
                {
                    var firstParent = parsedParent;

                    return [firstParent, .. ProcessChildNode(lines, columnStartIndex, lastProcessedIndex + 1, existingParentNode, out lastProcessedIndex)];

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
                if (TryParseParent(lines, columnStartIndex + 3, currentLineIndex, existingParentNode, out Node? parsedParent, out lastProcessedIndex))
                {
                    return new Node[] { parsedParent };
                }

                if (TryParseItem(lines, columnStartIndex + 2, currentLineIndex, existingParentNode, out Node? parsedItem))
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

        public bool TryParseItem(string[] lines, int columnStartIndex, int currentLineIndex, Node? existingNodeParent, [NotNullWhen(true)] out Node? item)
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
                    node.ParentNode = existingNodeParent;
                    item = node;
                    logger.LogDebug($"Parsed item: {node.Value}");
                    return true;
                }
            }

            return false;
        }
    }
}
