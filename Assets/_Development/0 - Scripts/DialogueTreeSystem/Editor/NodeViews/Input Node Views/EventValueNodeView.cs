using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using Dialogue_System.Nodes.Input.Basic;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class EventValueNodeView : OutputNodeView
    {
        private ObjectField _field;
        
        public EventValueNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Event Value Node";
            nodeType = NodeType.Input;
            
            CreatePort("Value", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(DialogueEvent));
            
            if (node == null) return;
            //Field
            var n = node as EventValueNode;
            _field = new ObjectField
            {
                objectType = typeof(DialogueEvent),
                value = n.value
            };

            _field.RegisterValueChangedCallback(evt =>
            {
                n.value = (DialogueEvent)evt.newValue;
            });
            
            outputContainer.Add(_field);
            outputContainer.style.flexDirection = FlexDirection.RowReverse;
        }


        public void SetObjectField(ScriptableObject scriptableObject)
        {
            _field.value = scriptableObject;
        }
        
        protected override void OnValuesChanged()
        {
            var n = node as EventValueNode;
            _field?.SetValueWithoutNotify(n.value);
        }
    }
}