using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using Dialogue_System.Nodes.Input.Basic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class TimeNodeView : OutputNodeView
    {
        private EnumField _enumField;
        
        public TimeNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Time Node";
            nodeType = NodeType.Input;
            
            CreatePort("Value", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(float));
            
            if (node == null) return;
            //Field
            var n = node as TimeNode;
            _enumField = new EnumField(TimeValues.Time)
            {
                style =
                {
                    minWidth = 60
                }
            };

            _enumField.SetValueWithoutNotify(n.timeValues);
            
            _enumField.RegisterValueChangedCallback(evt =>
            {
                n.timeValues = (TimeValues)evt.newValue;
            });

            _enumField.value = n.timeValues;
            
            outputContainer.Add(_enumField);
            outputContainer.style.flexDirection = FlexDirection.RowReverse;
        }
        
        protected override void OnValuesChanged()
        {
            var n = node as TimeNode;
            _enumField.SetValueWithoutNotify(n.timeValues);
        }
    }
}