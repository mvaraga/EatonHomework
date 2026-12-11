using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;



namespace EatonHomework.App
{
    internal class Node
    {
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        public required string Value { get; set; }
        public bool IsItem { get; set; }
        public required List<Node> ChildNodes { get; set; }
        public int Count { get { return ChildNodes.Count; } }

        public override string ToString() => JsonSerializer.Serialize(this, Options);
    }
}
