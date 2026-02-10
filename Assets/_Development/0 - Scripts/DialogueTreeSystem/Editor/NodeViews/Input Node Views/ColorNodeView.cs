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
    public class ColorNodeView : OutputNodeView
    {
        private ColorField _colorField;
        private ObjectField _objectField;
        
        public ColorNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Color Node";
            nodeType = NodeType.Input;
            
            CreatePort("Value", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(Color32));
            
            if (node == null) return;
            //Field
            var n = node as ColorNode;
            _colorField = new ColorField
            {
                style =
                {
                    maxWidth = 100
                },
                value = n.value
            };
            
            _colorField.RegisterValueChangedCallback(evt =>
            {
                n.value = evt.newValue;
                if (_objectField.value == null) return;
                
                var data = (ColorData)_objectField.value;
                data.SetValue(n.value);
            });

            _colorField.value = n.value;
            
            outputContainer.Add(_colorField);
            
            //Object field

            _objectField = new ObjectField
            {
                objectType = typeof(ColorData),
                value = n.data
            };

            if (_objectField.value != null)
            {
                n.data.onValueChanged += UpdateData;
            }

            _objectField.RegisterValueChangedCallback(evt =>
            {
                var data = (ColorData)evt.newValue;
                var previousData = (ColorData)evt.previousValue;
                
                n.data = data;
                
                if (data != null)
                {
                    _colorField.value = n.data.value;

                    if (previousData != null)
                        previousData.onValueChanged -= UpdateData;
                    
                    data.onValueChanged += UpdateData;
                }
                else
                {
                    previousData.onValueChanged -= UpdateData;
                    _colorField.value = default;
                }
            });

            outputContainer.Add(_objectField);
            outputContainer.style.flexDirection = FlexDirection.RowReverse;
        }

        public void UpdateData(Color32 newValue)
        {
            _colorField.value = newValue;
            
            var n = node as ColorNode;
            _objectField.SetValueWithoutNotify(n.data);
            n.value = newValue;
        }

        public void SetObjectField(ScriptableObject scriptableObject)
        {
            _objectField.value = scriptableObject;
        }
        
        protected override void OnValuesChanged()
        {
            var n = node as ColorNode;
            
            _colorField.value = n.value;
            _objectField.value = n.data;
        }
    }
}