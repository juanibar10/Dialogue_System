using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class AndNodeView : BidirectionNodeView
    {
        public AndNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "And";
            nodeType = NodeType.Logic;
            
            GeneratePorts();
        }

        protected override void GeneratePorts()
        {
            CreatePort("A", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(bool));
            CreatePort("B", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(bool));
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(bool));
        }
    }
}