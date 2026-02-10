using System;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using DialogueSystem.Editor.NodeViews;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace Dialogue_System.Editor
{
    public class WaitForTimeNodeView : BidirectionNodeView
    {
        private FloatField _timeField;
        private Label _labelField;
        private GroupBox _box;
        
        public WaitForTimeNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Wait Node";
            nodeType = NodeType.Flow;
            
            _box = new GroupBox
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginRight = 0,
                    marginLeft = 10,
                    paddingLeft = 0
                }
            };

            GeneratePorts(Port.Capacity.Single, Port.Capacity.Single, typeof(Flow), typeof(Flow));
            CreateTimeField();
            CreateLabelField();

            mainContainer.Add(_box);
          
        }
        

        protected override void GeneratePorts(Port.Capacity inputCapacity, Port.Capacity outputCapacity, Type inputType, Type outputType)
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(Flow));
            CreatePort("Time", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(float));
            
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Flow));

            SuscribeActionToPort("Time", HideValueField, ShowValueField);
        }

        private void HideValueField(Port obj, Edge edge)
        {
            _timeField.style.display = DisplayStyle.None;
            _labelField.style.display = DisplayStyle.Flex;
        }
        private void ShowValueField(Port obj, Edge edge)
        {
            _timeField.style.display = DisplayStyle.Flex;
            _labelField.style.display = DisplayStyle.None;
        }

        private void CreateTimeField()
        {
            var n = node as WaitForTimeNode;
            if (node == null) return;
            _timeField = new FloatField
            {
                style =
                {
                    minWidth = 90
                }
            };
            
            _timeField.SetValueWithoutNotify(n.duration);
            
            _timeField.RegisterValueChangedCallback(evt =>
            {
                n.duration = evt.newValue;
            });

            _box.Add(_timeField);
        }
        private void CreateLabelField()
        {
            var n = node as WaitForTimeNode;
            if (node == null) return;
            _labelField = new Label
            {
                style =
                {
                    fontSize = 12,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    minWidth = 90,
                    maxWidth = 350,
                    minHeight = 15,
                    maxHeight = 145,
                    backgroundColor = new StyleColor(new Color32(30, 30, 30, 255)),
                    whiteSpace = WhiteSpace.Normal,
                    unityTextAlign = TextAnchor.MiddleLeft,
                    display = DisplayStyle.None
                },
                text = n.duration.ToString()
            };
            
            _box.Add(_labelField);
        }
        
        protected override void OnValuesChanged()
        {
            if (node == null) return;
            var n = node as WaitForTimeNode;
            _timeField?.SetValueWithoutNotify(n.duration);
            if (_labelField != null) _labelField.text = n.duration.ToString();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            DesuscribeActionToPort("Time", HideValueField, ShowValueField);
        }
    }
}