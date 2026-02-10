using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using Dialogue_System.Nodes.Input.Basic;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class ConstantNodeView : OutputNodeView
    {
        private EnumField _enumField;
        
        public ConstantNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Constant Node";
            nodeType = NodeType.Input;
            
            CreatePort("Value", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(float));
            
            if (node == null) return;
            //Field
            var n = node as ConstantNode;
            _enumField = new EnumField(ConstantValue.PI)
            {
                style =
                {
                    minWidth = 60
                },
                value = n.constant
            };

            _enumField.RegisterValueChangedCallback(evt =>
            {
                n.constant = (ConstantValue)evt.newValue;
            });

            _enumField.value = n.constant;
            
            outputContainer.Add(_enumField);
            outputContainer.style.flexDirection = FlexDirection.RowReverse;
        }
        
        protected override void OnValuesChanged()
        {
            var n = node as ConstantNode;
            _enumField.value = n.constant;
        }
    }
}