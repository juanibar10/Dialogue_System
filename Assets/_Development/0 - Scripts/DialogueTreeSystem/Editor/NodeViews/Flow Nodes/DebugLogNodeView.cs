using System;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class DebugLogNodeView : BidirectionNodeView
    {
        private TextField _textField;
        private Label _labelField;
        private GroupBox _box;
        
        public DebugLogNodeView(Node node, DialogueView view) : base(node,view)
        {
            title = "DebugLog Node";
            nodeType = NodeType.Flow;
            
            _box = new GroupBox
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginRight = 0,
                    marginLeft = 0,
                    paddingLeft = 0
                }
            };
            
            GeneratePorts(Port.Capacity.Single, Port.Capacity.Single, typeof(Flow), typeof(Flow));
            CreateTextField();
            CreateLabelField();
            
            mainContainer.Add(_box);
        }

        protected override void GeneratePorts(Port.Capacity inputCapacity, Port.Capacity outputCapacity, Type inputType, Type outputType)
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(Flow));
            CreatePort("Log", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(string));
            
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Flow));
            SuscribeActionToPort("Log", HideValueField, ShowValueField);
        }

        #region Create UI

            private void HideValueField(Port port, Edge edge)
            {
                _textField.style.display = DisplayStyle.None;
                _labelField.style.display = DisplayStyle.Flex;
            }
            private void ShowValueField(Port port, Edge edge)
            {
                _textField.style.display = DisplayStyle.Flex;
                _labelField.style.display = DisplayStyle.None;
            }

            private void CreateTextField()
            {
                var n = node as DebugLogNode;
                _textField = new TextField
                {
                    style =
                    {
                        fontSize = 12,
                        unityFontStyleAndWeight = FontStyle.Bold,
                        minWidth = 90,
                        maxWidth = 200,
                        minHeight = 15,
                        maxHeight = 145,
                        backgroundColor = new StyleColor(new Color32(30, 30, 30, 255)),
                        whiteSpace = WhiteSpace.Normal
                    },
                    multiline = true
                };
                if(node != null) _textField.SetValueWithoutNotify(n.message);

                if(node != null) _textField.RegisterValueChangedCallback(evt => { n.message = evt.newValue; });

                _box.Add(_textField);
            }
            private void CreateLabelField()
            {
                var n = node as DebugLogNode;
                if (node == null) return;
                
                _labelField = new Label
                {
                    style =
                    {
                        fontSize = 12,
                        unityFontStyleAndWeight = FontStyle.Bold,
                        minWidth = 90,
                        maxWidth = 200,
                        minHeight = 15,
                        maxHeight = 145,
                        backgroundColor = new StyleColor(new Color32(30, 30, 30, 255)),
                        whiteSpace = WhiteSpace.Normal,
                        unityTextAlign = TextAnchor.MiddleLeft,
                        display = DisplayStyle.None
                    },
                    text = n.message
                };

                _box.Add(_labelField);
            }

        #endregion

        public override void OnDestroy()
        {
            base.OnDestroy();
            DesuscribeActionToPort("Log", HideValueField, ShowValueField);
        }

        protected override void OnValuesChanged()
        {
            var n = node as DebugLogNode;
            if(node != null) _textField?.SetValueWithoutNotify(n.message);
            if (_labelField != null) _labelField.text = n.message;
        }
    }
}