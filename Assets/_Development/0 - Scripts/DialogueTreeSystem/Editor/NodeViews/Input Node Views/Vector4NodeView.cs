using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using Dialogue_System.Nodes.Input.Basic;
using DialogueSystem.ScriptableObjects;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class Vector4NodeView : OutputNodeView
    {
        private Vector4Field _field;
        private ObjectField _objectField;
        
        public Vector4NodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Vector 4 Node";
            nodeType = NodeType.Input;
            
            CreatePort("Value", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(Vector4));
            
            if (node == null) return;
            //Field
            var n = node as Vector4Node;
            _field = new Vector4Field
            {
                value = n.value
            };

            _field.RegisterValueChangedCallback(evt =>
            {
                n.value = evt.newValue;
                if (_objectField.value == null) return;

                var booleanData = (Vector4Data)_objectField.value;
                booleanData.value = n.value;
            });

            _field.value = n.value;
            
            outputContainer.Add(_field);
            
            //Object field

            _objectField = new ObjectField
            {
                objectType = typeof(Vector4Data),
                value = n.data
            };

            if (_objectField.value != null)
            {
                n.data.onValueChanged += UpdateData;
            }
            
            _objectField.RegisterValueChangedCallback(evt =>
            {
                var data = (Vector4Data)evt.newValue;
                var previousData = (Vector4Data)evt.previousValue;
                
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

        public void UpdateData(Vector4 newValue)
        {
            _field.value = newValue;

            var n = node as Vector4Node;
            _objectField.SetValueWithoutNotify(n.data);
            n.value = newValue;
        }

        public void SetObjectField(ScriptableObject scriptableObject)
        {
            _objectField.value = scriptableObject;
        }

        protected override void OnValuesChanged()
        {
            var n = node as Vector4Node;
            _field.value = n.value;
            _objectField.value = n.data;
            
        }
    }
}