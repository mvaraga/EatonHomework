using Microsoft.Extensions.Logging;

using System.Diagnostics.CodeAnalysis;

namespace EatonHomework.App
{
    internal sealed class Parser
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
            var firstLine = lines[0];

            if (string.IsNullOrWhiteSpace(firstLine) || !firstLine.StartsWith(PARENT_TOKEN, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException($"The first line must be root direction starting with the '{PARENT_TOKEN}' token.");
            }

            var rootNode = new Node
            {
                Value = firstLine.Substring(PARENT_TOKEN.Length).Trim(),
                IsItem = false,
                ChildNodes = new List<Node>(),
                ParentNode = null
            };


            if (lines.Length > 1)
            {
                int lineIndex = 1;
                rootNode.ChildNodes = [.. ProcessChildNodes(lines, ref lineIndex, columnStartIndex, rootNode)];
            }
            logger.LogDebug("Parsed root node: {Value} with {ChildNodesCount} child nodes.", rootNode.Value, rootNode.ChildNodes.Count);

            return rootNode;
        }

        private bool TryParseParent(string[] lines, ref int lineIndex, int columnStartIndex, Node? existingParentNode, [NotNullWhen(true)] out Node? parent)
        {
            columnStartIndex += PARENT_INDENTATION;
            var line = lines[lineIndex];
            parent = null;
            var plusIndex = line.IndexOf(PARENT_TOKEN, columnStartIndex);
            if (plusIndex >= 0)
            {
                var value = line.Substring(plusIndex + PARENT_TOKEN.Length).Trim();
                logger.LogDebug("Parsing parent: {Value}", value);

                var node = new Node
                {
                    Value = value,
                    IsItem = false,
                    ChildNodes = [],
                    ParentNode = existingParentNode
                };
                lineIndex++;
                node.ChildNodes = [.. ProcessChildNodes(lines, ref lineIndex, columnStartIndex, node)];

                parent = node;
                logger.LogDebug("Parsed parent: {Value}", node.Value);
                return true;
            }
            return false;
        }


        private Node[] ProcessChildNodes(string[] lines, ref int lineIndex, int columnStartIndex, Node? existingParentNode)
        {
            var line = lines[lineIndex];

            if (line[columnStartIndex] == NOT_LAST_CHILD_TOKEN)
            {
                if (TryParseParent(lines, ref lineIndex, columnStartIndex, existingParentNode, out Node? parsedParent))
                {
                    return [parsedParent, .. ProcessChildNodes(lines, ref lineIndex, columnStartIndex, existingParentNode)];
                }

                // support for multiple items under the same parent (not defined in specification)
                if (TryParseItem(lines, ref lineIndex, columnStartIndex, existingParentNode, out Node? parsedItem))
                {
                    return [parsedItem, .. ProcessChildNodes(lines, ref lineIndex, columnStartIndex, existingParentNode)];
                }
            }
            else if (line[columnStartIndex] == LAST_CHILD_TOKEN)
            {
                if (TryParseParent(lines, ref lineIndex, columnStartIndex, existingParentNode, out Node? parsedParent))
                {
                    return [parsedParent];
                }

                if (TryParseItem(lines, ref lineIndex, columnStartIndex, existingParentNode, out Node? parsedItem))
                {   
                    return [parsedItem];
                }
            }
            throw new InvalidDataException($"Unexpected syntax at line {lineIndex} at column {columnStartIndex}");

        }

        private bool TryParseItem(string[] lines, ref int lineIndex, int columnStartIndex, Node? existingNodeParent, [NotNullWhen(true)] out Node? item)
        {
            var line = lines[lineIndex];
            columnStartIndex += ITEM_INDENTATION;
            item = null;
            if (!string.IsNullOrWhiteSpace(line))
            {
                var minusIndex = line.IndexOf(ITEM_TOKEN, columnStartIndex);
                if (minusIndex >= 0)
                {
                    var node = new Node
                    {
                        Value = line.Substring(minusIndex + ITEM_TOKEN.Length).Trim(),
                        IsItem = true,
                        ChildNodes = [],
                        ParentNode = existingNodeParent
                    };
                    lineIndex++;
                    item = node;
                    logger.LogDebug("Parsed item: {Value}", node.Value);
                    return true;
                }
            }

            return false;
        }
    }
}
