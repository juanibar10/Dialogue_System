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
    public class BooleanNodeView : OutputNodeView
    {
        private Toggle _field;
        private ObjectField _objectField;
        
        public BooleanNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Bool Node";
            nodeType = NodeType.Input;
            
            CreatePort("Value", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(bool));
            
            if (node == null) return;
            //Field
            var n = node as BooleanNode;
            _field = new Toggle
            {
                value = n.value
            };

            _field.RegisterValueChangedCallback(evt =>
            {
                n.value = evt.newValue;
                if (_objectField.value == null) return;
                
                var data = (BooleanData)_objectField.value;
                data.SetValue(n.value);
            });
            
            outputContainer.Add(_field);
            
            //Object field

            _objectField = new ObjectField
            {
                objectType = typeof(BooleanData),
                value = n.data
            };

            if (_objectField.value != null)
            {
                n.data.onValueChanged += UpdateData;
            }
            
            _objectField.RegisterValueChangedCallback(evt =>
            {
                var data = (BooleanData)evt.newValue;
                var previousData = (BooleanData)evt.previousValue;
                
                n.data = data;
                
                if (data != null)
                {
                    _field.value = n.data.value;

                    if (previousData != null)
                        previousData.onValueChanged -= UpdateData;
                    
                    data.onValueChanged += UpdateData;
                }
                else
                {
                    previousData.onValueChanged -= UpdateData;
                    _field.value = default;
                }
            });

            outputContainer.Add(_objectField);
            outputContainer.style.flexDirection = FlexDirection.RowReverse;
        }

        public void SetObjectField(ScriptableObject scriptableObject)
        {
            _objectField.value = scriptableObject;
        }

        public void UpdateData(bool newValue)
        {
            _field.value = newValue;
            
            var n = node as BooleanNode;
            _objectField.SetValueWithoutNotify(n.data);
            n.value = newValue;
        }
        

        protected override void OnValuesChanged()
        {
            var n = node as BooleanNode;
            
            _field.value = n.value;
            _objectField.value = n.data;
        }
    }
}