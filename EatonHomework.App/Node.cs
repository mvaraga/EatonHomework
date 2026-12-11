using System;
using System.Collections.Generic;
using System.Text;

namespace EatonHomework.App
{
    internal class Node
    {
        public required string Value { get; set; }
        public bool IsItem { get; set; }
        public required List<Node> ChildNodes { get; set; }
        public int Count { get { return ChildNodes.Count; } }
    }
}
