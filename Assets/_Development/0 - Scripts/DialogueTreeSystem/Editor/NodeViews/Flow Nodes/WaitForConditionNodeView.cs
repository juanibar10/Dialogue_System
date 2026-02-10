using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class WaitForConditionNodeView : BidirectionNodeView
    {
        private Toggle _checkValueToggle;
        
        public WaitForConditionNodeView(Node node, DialogueView view) : base(node,view)
        {
            title = "Wait For Condition Node";
            GeneratePorts();
            nodeType = NodeType.Flow;

            if (node == null) return;

            var n = node as WaitForConditionNode;

            _checkValueToggle = new Toggle
            {
                label = "Check Value",
                value = n.checkValue,
                style =
                {
                    paddingTop = 10,
                    paddingLeft = 10
                }
            };

            _checkValueToggle.labelElement.style.minWidth = 60;

            _checkValueToggle.RegisterValueChangedCallback(evt => { n.checkValue = evt.newValue; });
            mainContainer.Add(_checkValueToggle);
        }

        protected override void GeneratePorts()
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(Flow));
            CreatePort("Condition", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(bool));

            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Flow));
        }

        
        protected override void OnValuesChanged()
        {
            var n = node as WaitForConditionNode;

            if (node != null) _checkValueToggle?.SetValueWithoutNotify(n.checkValue);
        }
    }
}