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
    public class FloatNodeView : OutputNodeView
    {
        private FloatField _field;
        private ObjectField _objectField;
        
        public FloatNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Float Node";
            nodeType = NodeType.Input;
            
            CreatePort("Value", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(float));
            
            if (node == null) return;
            //Field
            var n = node as FloatNode;
            _field = new FloatField
            {
                style =
                {
                    maxWidth = 100
                },
                value = n.value
            };

            _field.RegisterValueChangedCallback(evt =>
            {
                n.value = evt.newValue;
                if (_objectField.value == null) return;
                
                var data = (FloatData)_objectField.value;
                data.SetValue(n.value);
            });
            
            outputContainer.Add(_field);
            
            //Object field

            _objectField = new ObjectField
            {
                objectType = typeof(FloatData),
                value = n.data
            };

            if (_objectField.value != null)
            {
                n.data.onValueChanged += UpdateData;
            }

            _objectField.RegisterValueChangedCallback(evt =>
            {
                var data = (FloatData)evt.newValue;
                var previousData = (FloatData)evt.previousValue;
                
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
        
        public void UpdateData(float newValue)
        {
            _field.value = newValue;
            
            var n = node as FloatNode;
            _objectField.SetValueWithoutNotify(n.data);
            n.value = newValue;
        }
        

        public void SetObjectField(ScriptableObject scriptableObject)
        {
            _objectField.value = scriptableObject;
        }
        
        protected override void OnValuesChanged()
        {
            var n = node as FloatNode;
            
            _field.value = n.value;
            _objectField.value = n.data;
        }
    }
}