using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class NotNodeView : BidirectionNodeView
    {
        public NotNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Not";
            nodeType = NodeType.Logic;
            
            base.GeneratePorts(Port.Capacity.Single, Port.Capacity.Single, typeof(bool), typeof(bool));
            
        }
    }
}