using Dialogue_System;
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
    public class CharacterNodeView : OutputNodeView
    {
        private ObjectField _field;
        
        public CharacterNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Character Node";
            nodeType = NodeType.Input;
            
            CreatePort("Value", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(Character));
            
            if (node == null) return;
            //Field
            var n = node as CharacterNode;
            _field = new ObjectField
            {
                objectType = typeof(Character),
                value = n.value
            };

            _field.RegisterValueChangedCallback(evt =>
            {
                n.value = (Character)evt.newValue;
            });

            _field.value = n.value;
            
            outputContainer.Add(_field);
            outputContainer.style.flexDirection = FlexDirection.RowReverse;
        }

        public void SetObjectField(ScriptableObject scriptableObject)
        {
            _field.value = scriptableObject;
        }

        protected override void OnValuesChanged()
        {
            var n = node as CharacterNode;
            _field?.SetValueWithoutNotify(n.value);
        }
    }
}