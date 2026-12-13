using System.Text.Json;
using System.Text.Json.Serialization;

namespace EatonHomework.App
{
    internal sealed class Node
    {
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        public required string Value { get; set; }

        public bool IsItem { get; set; }
        
        public required List<Node> ChildNodes { get; set; }

        /// <summary>
        /// ParentNode is used to keep track of the parent node in the tree structure.
        /// It is marked with [JsonIgnore] to prevent circular references during serialization.
        /// This property is not required for the functionality of the Node class, but it can be useful for traversing the tree or finding the path to a specific item.
        /// </summary>
        /// <remarks>
        /// When deserializing a Node object, the ParentNode property will be null, and it should be set manually if needed.
        /// </remarks>
        [JsonIgnore]
        public Node? ParentNode { get; set; }

        /// <summary>
        /// Serializes the ParentNode's Value for JSON output, providing a way to see the parent value without including the entire parent object.
        /// </summary>
        public string? Parent => ParentNode?.Value;

        public override string ToString() => JsonSerializer.Serialize(this, Options);

        public IReadOnlyList<Node> GetItems()
        {
            var items = new List<Node>();
            if (IsItem)
            {
                items.Add(this);
            }
            foreach (var child in ChildNodes)
            {
                items.AddRange(child.GetItems());
            }
            return items;
        }
    }
}
