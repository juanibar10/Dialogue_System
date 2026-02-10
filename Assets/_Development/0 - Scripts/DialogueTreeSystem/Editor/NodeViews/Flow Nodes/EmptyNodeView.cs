using System.Linq;
using Dialogue_System.Editor.Manipulators;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class EmptyNodeView : BidirectionNodeView
    {
        public EmptyNodeView(Node node, DialogueView view) : base(node, view)
        {
            this.AddManipulator(new DoubleClickable(_ => { view.RemoveEmptyNode(this); }));

            nodeType = NodeType.Flow;
            titleContainer.style.height = 0;

            style.height = 25;

            var contentC = Children().ToList()[0].Children().ToList()[1];
            contentC.style.flexWrap = Wrap.Wrap;

            base.GeneratePorts("", "", Port.Capacity.Single, Port.Capacity.Single,
                typeof(Flow), typeof(Flow));
            
            
            var offset = new Vector2(65f / 2f, 33f / 2);
            var pos = node.position - offset;
            SetPosition(new Rect(pos, contentRect.size));
        }
    }
}