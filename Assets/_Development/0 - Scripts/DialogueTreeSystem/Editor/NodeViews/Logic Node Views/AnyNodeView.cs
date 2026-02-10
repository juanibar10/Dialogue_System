using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class AnyNodeView : BidirectionNodeView
    {
        public AnyNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Any";
            nodeType = NodeType.Logic;
            
            base.GeneratePorts(Port.Capacity.Multi, Port.Capacity.Single, typeof(float), typeof(bool));
            
        }
    }
}