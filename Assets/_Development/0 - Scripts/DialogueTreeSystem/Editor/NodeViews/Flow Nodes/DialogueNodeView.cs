using System;
using Dialogue_System;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class DialogueNodeView : BidirectionNodeView
    {
        private Toggle _isBarkField;
        
        //Character field
        private ObjectField _characterField;
        
        //Dialogue field
        private TextField _keyField;
        private Label _lineLabel;
        private ScrollView _scrollView;
        
        public DialogueNodeView(Node node, DialogueView view) : base(node,view)
        {
            title = "Dialogue Node";
            nodeType = NodeType.Flow;
            
            GeneratePorts(Port.Capacity.Single, Port.Capacity.Multi, typeof(Flow), typeof(Flow));
            
            if (node == null) return;
            
            CreateIsBarkField();
            CreateCharacterField();
            CreateDialogueField();

            mainContainer.style.flexDirection = FlexDirection.Column;
        }

        private void CreateIsBarkField()
        {
            var n = node as DialogueNode;

            _isBarkField = new Toggle
            {
                label = "Is Bark",
                value = n != null && n.isBark,
                style =
                {
                    paddingTop = 10,
                    paddingLeft = 10
                }
            };

            _isBarkField.labelElement.style.minWidth = 60;

            _isBarkField.RegisterValueChangedCallback(evt =>
            {
                if (n != null) n.isBark = evt.newValue;
            });
            mainContainer.Add(_isBarkField);
        }

        protected override void GeneratePorts(Port.Capacity inputCapacity, Port.Capacity outputCapacity, Type inputType, Type outputType)
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(Flow));
            
            CreatePort("Character", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(Character));
            CreatePort("Dialogue", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(string));
            
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(Flow));
            
            SuscribeActionToPort("Character", HideCharacterField, ShowCharacterField);
            SuscribeActionToPort("Dialogue", HideDialogueField, ShowDialogueField);
        }
        

        #region Create UI
        
        //Character
        private void HideCharacterField(Port obj, Edge edge)
        {
            _characterField.style.display = DisplayStyle.None;
        }
        private void ShowCharacterField(Port obj, Edge edge)
        {
            _characterField.style.display = DisplayStyle.Flex;
        }

        private void CreateCharacterField()
        {
            var n = node as DialogueNode;
            _characterField = new ObjectField
            {
                objectType = typeof(Character),
                style =
                {
                    minWidth = 90,
                    height = 20,
                    flexGrow = 0,
                    backgroundColor = new StyleColor(new Color32(30, 30, 30, 255)),
                    marginTop = 10,
                    marginLeft = 10,
                    marginRight = 10
                }
            };
            
            _characterField.RegisterValueChangedCallback(evt =>
            {
                if(n != null) n.character = (Character)evt.newValue;
            });

            if(n != null) _characterField.value = n.character;
            mainContainer.Add(_characterField);
        }

        //Dialogue
        private void HideDialogueField(Port obj, Edge edge)
        {
            _keyField.style.display = DisplayStyle.None;
            _lineLabel.style.display = DisplayStyle.None;
        }
        private void ShowDialogueField(Port obj, Edge edge)
        {
            _keyField.style.display = DisplayStyle.Flex;
            _lineLabel.style.display = DisplayStyle.Flex;
        }

        private void CreateDialogueField()
        {
            var n = node as DialogueNode;
            _keyField = new TextField
            {
                style =
                {
                    fontSize = 12,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    minWidth = 150,
                    maxWidth = 300,
                    minHeight = 15,
                    maxHeight = 145,
                    backgroundColor = new StyleColor(new Color32(30, 30, 30, 255)),
                    whiteSpace = WhiteSpace.Normal,
                    marginTop = 10,
                    marginLeft = 10,
                    marginRight = 10,
                    marginBottom = 10
                },
                multiline = true
            };

            _lineLabel = new Label
            {
                style =
                {
                    fontSize = 12,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    minWidth = 150,
                    maxWidth = 265,
                    minHeight = 15,
                    maxHeight = 135,
                    backgroundColor = new StyleColor(new Color32(30, 30, 30, 255)),
                    whiteSpace = WhiteSpace.Normal,
                    marginLeft = 10,
                    overflow = Overflow.Visible,
                    textOverflow = TextOverflow.Ellipsis
                }
            };
            
            // Create the ScrollView
            _scrollView = new ScrollView
            {
                horizontalScrollerVisibility = ScrollerVisibility.Hidden, // Assuming you only want vertical scrolling
                style =
                {
                    minHeight = 15,
                    maxHeight = 115,
                    marginBottom = 10,
                    marginRight = 10
                } // Set the height to match the maxHeight of your label
            };

            _lineLabel.style.maxHeight = new StyleLength(StyleKeyword.None); // Remove maxHeight restriction

            _scrollView.Add(_lineLabel);

            if(n != null)
            {
                _keyField.SetValueWithoutNotify(n.key);
                var line = string.IsNullOrEmpty(n.key) ? null : LocalizationSystem.GetLocalisedValue(n.key);
                _lineLabel.text = line?.Line;
                
                
                _keyField.RegisterValueChangedCallback(evt =>
                {
                    n.key = evt.newValue;
                    var l = string.IsNullOrEmpty(n.key) ? null : LocalizationSystem.GetLocalisedValue(n.key);
                    
                    n.line = l?.Line;
                    _lineLabel.text =  n.line;
                });
            }

            mainContainer.Add(_keyField);
            mainContainer.Add(_scrollView);
        }
        #endregion

        
        protected override void OnValuesChanged()
        {
            var n = node as DialogueNode;

            if (n == null) return;
            
            _isBarkField?.SetValueWithoutNotify(n.isBark);

            _characterField?.SetValueWithoutNotify(n.character);

            _keyField?.SetValueWithoutNotify(n.key);
            
            var line = string.IsNullOrEmpty(n.key) ? null : LocalizationSystem.GetLocalisedValue(n.key);
            _lineLabel.text = line?.Line;
        }
        public override void OnDestroy()
        {
            base.OnDestroy();
            
            DesuscribeActionToPort("Character", HideCharacterField, ShowCharacterField);
            DesuscribeActionToPort("Dialogue", HideDialogueField, ShowDialogueField);
        }
    }
}