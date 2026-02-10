using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class IsInfiniteNodeView : BidirectionNodeView
    {
        public IsInfiniteNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Is Infinite";
            nodeType = NodeType.Logic;
            
            base.GeneratePorts(Port.Capacity.Single, Port.Capacity.Single, typeof(float), typeof(bool));
            
        }
    }
}