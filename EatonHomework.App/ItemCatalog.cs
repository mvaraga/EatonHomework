namespace EatonHomework.App
{
    internal class ItemCatalog
    {
        private readonly Parser parser;

        public ItemCatalog(Parser parser)
        {
            this.parser = parser;
        }

        public IReadOnlyList<Node> GetSortedItems(string[] lines)
        {
            var root = parser.ParseLines(lines);
            var items = root.GetItems();
            var sortedItems = parser.SortItems(items);
            return sortedItems;
        }

        public IReadOnlyList<string> GetItemPath(Node item)
        {
            if (item is null)
            {
                throw new ArgumentNullException(nameof(item), "The provided item cannot be null.");
            }

            if (item.IsItem == false)
            {
                throw new ArgumentException("The provided node is not an item.");
            }

            var node = item;
            var path = new List<string>();
            while (node != null)
            {
                path.Add(node.Value);
                node = node.ParentNode;
            }
            path.Reverse();
            return path;
        }
    }
}
