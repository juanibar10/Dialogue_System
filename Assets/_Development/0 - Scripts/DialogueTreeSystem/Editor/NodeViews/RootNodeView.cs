using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class RootNodeView : OutputNodeView
    {
        public RootNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Root Node";
            nodeType = NodeType.Flow;;
            capabilities &= ~Capabilities.Deletable;

            base.GeneratePorts(Port.Capacity.Single, typeof(Flow));
        }
    }
}