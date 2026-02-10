using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class IsNaNNodeView : BidirectionNodeView
    {
        public IsNaNNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Is NaN";
            nodeType = NodeType.Logic;
            
            base.GeneratePorts(Port.Capacity.Single, Port.Capacity.Single, typeof(float), typeof(bool));
            
        }
    }
}