using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class BranchNodeView : BidirectionNodeView
    {
        public BranchNodeView(Node node, DialogueView view) : base(node,view)
        {
            title = "Branch Node";
            
            GeneratePorts();
            nodeType = NodeType.Flow;
        }

        protected override void GeneratePorts()
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(Flow));
            CreatePort("Condition", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(bool));
            
            CreatePort("True", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Flow));
            CreatePort("False", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Flow));
        }
    }
}