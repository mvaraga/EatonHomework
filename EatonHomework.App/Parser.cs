using Microsoft.Extensions.Logging;

using System.Diagnostics.CodeAnalysis;

namespace EatonHomework.App
{
    internal class Parser
    {
        private const int ITEM_INDENTATION = 2; // length of "└─" or "├─" before "- Item: "
        private const int PARENT_INDENTATION = 3; // length of "├──" or "└──" before "+ "
        private const char NOT_LAST_CHILD_TOKEN = '├';
        private const string PARENT_TOKEN = "+ ";
        private const char LAST_CHILD_TOKEN = '└';
        private const string ITEM_TOKEN = "─ Item: ";
        private readonly ILogger<Parser> logger;

        public Parser(ILogger<Parser> logger)
        {
            this.logger = logger;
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

            if (string.IsNullOrWhiteSpace(line) || !line.StartsWith(PARENT_TOKEN, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"The first line must be root direction starting with the '{PARENT_TOKEN}' token.");
            }

            var rootNode = new Node
            {
                Value = line.Substring(PARENT_TOKEN.Length).Trim(),
                IsItem = false,
                ChildNodes = new List<Node>(),
                ParentNode = null
            };

            logger.LogDebug($"Parsed root node: {rootNode.Value} with {rootNode.ChildNodes.Count} child nodes.");

            if (lines.Length > 1)
            {
                rootNode.ChildNodes = [.. ProcessChildNode(lines, columnStartIndex, currentLineIndex + 1, rootNode, out _)];
            }

            return rootNode;
        }

        private bool TryParseParent(string[] lines, int columnStartIndex, int currentLineIndex, Node? existingParentNode, [NotNullWhen(true)] out Node? parent, out int lastProcessedIndex)
        {
            columnStartIndex += PARENT_INDENTATION;
            lastProcessedIndex = currentLineIndex;
            var line = lines[currentLineIndex];
            parent = null;
            var plusIndex = line.IndexOf(PARENT_TOKEN, columnStartIndex);
            if (plusIndex >= 0)
            {
                var value = line.Substring(plusIndex + PARENT_TOKEN.Length).Trim();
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

            var line = lines[currentLineIndex];

            if (line[columnStartIndex] == NOT_LAST_CHILD_TOKEN)
            {
                if (TryParseParent(lines, columnStartIndex, currentLineIndex, existingParentNode, out Node? parsedParent, out lastProcessedIndex))
                {
                    var firstParent = parsedParent;

                    return [firstParent, .. ProcessChildNode(lines, columnStartIndex, lastProcessedIndex + 1, existingParentNode, out lastProcessedIndex)];
                }

                // support for multiple items under the same parent (not defined in specification)
                if (TryParseItem(lines, columnStartIndex, currentLineIndex, existingParentNode, out Node? parsedItem))
                {
                    return [parsedItem, .. ProcessChildNode(lines, columnStartIndex, lastProcessedIndex + 1, existingParentNode, out lastProcessedIndex)];
                }
            }
            else if (line[columnStartIndex] == LAST_CHILD_TOKEN)
            {
                if (TryParseParent(lines, columnStartIndex, currentLineIndex, existingParentNode, out Node? parsedParent, out lastProcessedIndex))
                {
                    return new Node[] { parsedParent };
                }

                if (TryParseItem(lines, columnStartIndex, currentLineIndex, existingParentNode, out Node? parsedItem))
                {
                    return new Node[] { parsedItem };
                }
            }
            throw new InvalidDataException($"Unexpected syntax at line {currentLineIndex} at column {columnStartIndex}");

        }

        public bool TryParseItem(string[] lines, int columnStartIndex, int currentLineIndex, Node? existingNodeParent, [NotNullWhen(true)] out Node? item)
        {
            columnStartIndex += ITEM_INDENTATION;
            item = null;
            var line = lines[currentLineIndex];
            if (!string.IsNullOrWhiteSpace(line))
            {
                var minusIndex = line.IndexOf(ITEM_TOKEN, columnStartIndex);
                if (minusIndex >= 0)
                {
                    var node = new Node
                    {
                        Value = line.Substring(minusIndex + ITEM_TOKEN.Length).Trim(),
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
