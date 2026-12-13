namespace EatonHomework.App
{
    internal class ItemCatalog
    {
        private readonly Parser parser;
        private readonly FileReader fileReader;
        private Node? root;

        public ItemCatalog(Parser parser, FileReader fileReader)
        {
            this.parser = parser;
            this.fileReader = fileReader;
        }

        public void LoadFile(string path)
        {
            var lines = fileReader.ReadFile(path);
            root = parser.ParseLines(lines);
        }

        public IReadOnlyList<Node> GetSortedItems()
        {
            if (root is null)
            {
                throw new InvalidOperationException("The root node is not initialized. Please call LoadFile() before calling GetSortedItems().");
            }

            var items = root.GetItems();
            var sortedItems = SortItems(items);
            return sortedItems;
        }

        public IReadOnlyList<string> GetItemPath(Node item)
        {
            if (root is null)
            {
                throw new InvalidOperationException("The root node is not initialized. Please call LoadFile() before calling GetItemPath().");
            }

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
        private IReadOnlyList<Node> SortItems(IEnumerable<Node> items)
        {
            var sortedItems = new List<Node>(items);
            sortedItems.Sort((x, y) => string.Compare(x.Value, y.Value, StringComparison.OrdinalIgnoreCase));
            return sortedItems;
        }
    }
}
