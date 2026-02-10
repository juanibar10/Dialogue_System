using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews.Math_Node_Views
{
    public class SubstractNodeView : BidirectionNodeView
    {
        public SubstractNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Substract";
            GeneratePorts();
            nodeType = NodeType.Math;
        }

        protected override void GeneratePorts()
        {
            CreatePort("A", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(float));
            CreatePort("B", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(float));
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(float));
        }
    }
}