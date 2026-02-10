using System;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class EventNodeView : BidirectionNodeView
    {
        //Time
        private FloatField _timeField;
        private Label _timeLabel;
        private GroupBox _timeBox;
        
        //Time
        private FloatField _delayTimeField;
        private Label _delayTimeLabel;
        private GroupBox _delayTimeBox;

        //Event
        private ObjectField _eventField;
        private Label _eventLabel;
        private GroupBox _eventBox;

        public EventNodeView(Node node, DialogueView view) : base(node, view)
        {
            nodeType = NodeType.Flow;
            title = "Event Node";

            //Time
            _timeBox = new GroupBox
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginRight = 0,
                    marginLeft = 5,
                    paddingLeft = 0,
                    paddingBottom = -30
                }
            };
            
            //Time
            _delayTimeBox = new GroupBox
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginRight = 0,
                    marginLeft = 5,
                    paddingLeft = 0,
                    paddingBottom = -30
                }
            };

            //Event
            _eventBox = new GroupBox
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginRight = 0,
                    marginLeft = 10,
                    paddingLeft = 0,
                    paddingTop = 0
                }
            };

            GeneratePorts(Port.Capacity.Multi, Port.Capacity.Single, typeof(Flow), typeof(Flow));
            
            CreateTimeField();
            
            CreateDelayTimeField();
            
            CreateEventField();


            mainContainer.Add(_timeBox);
            mainContainer.Add(_delayTimeBox);
            mainContainer.Add(_eventBox);

            mainContainer.style.flexDirection = FlexDirection.Column;
        }
        
        protected override void GeneratePorts(Port.Capacity inputCapacity, Port.Capacity outputCapacity, Type inputType, Type outputType)
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(Flow));
            
            CreatePort("Time", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(float));
            CreatePort("Delay Time", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(float));
            CreatePort("Event", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(DialogueEvent));
            
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Flow));
            
            SuscribeActionToPort("Time", HideTimeField, ShowTimeField);
            SuscribeActionToPort("Delay Time", HideDelayTimeField, ShowDelayTimeField);
            SuscribeActionToPort("Event", HideEventField, ShowEventField);
        }
        
        //Time

        private void HideTimeField(Port obj, Edge edge)
        {
            _timeField.style.display = DisplayStyle.None;
            //_delayTimeLabel.style.display = DisplayStyle.Flex;
        }

        private void ShowTimeField(Port obj, Edge edge)
        {
            _timeField.style.display = DisplayStyle.Flex;
            //_delayTimeLabel.style.display = DisplayStyle.None;
        }

        private void CreateTimeField()
        {
            var n = node as EventNode;
            _timeField = new FloatField
            {
                style =
                {
                    minWidth = 90,
                    height = 20,
                    alignSelf = Align.Center,
                    backgroundColor = new StyleColor(new Color32(30, 30, 30, 255))
                }
            };
            if (node == null) return;
            _timeField.RegisterValueChangedCallback(evt => { n.eventTime = evt.newValue; });

            _timeField.value = n.eventTime;

            _timeBox.Add(_timeField);
        }
        
        //Delay Time

        private void HideDelayTimeField(Port obj, Edge edge)
        {
            _delayTimeField.style.display = DisplayStyle.None;
        }

        private void ShowDelayTimeField(Port obj, Edge edge)
        {
            _delayTimeField.style.display = DisplayStyle.Flex;
        }

        private void CreateDelayTimeField()
        {
            var n = node as EventNode;
            _delayTimeField = new FloatField
            {
                style =
                {
                    minWidth = 90,
                    height = 20,
                    alignSelf = Align.Center,
                    backgroundColor = new StyleColor(new Color32(30, 30, 30, 255))
                }
            };
            if (node == null) return;
            _delayTimeField.RegisterValueChangedCallback(evt => { n.delayTime = evt.newValue; });

            _delayTimeField.value = n.delayTime;

            _delayTimeBox.Add(_delayTimeField);
        }


        //Event

        private void HideEventField(Port obj, Edge edge)
        {
            _eventField.style.display = DisplayStyle.None;
            //_eventLabel.style.display = DisplayStyle.Flex;
        }

        private void ShowEventField(Port obj, Edge edge)
        {
            _eventField.style.display = DisplayStyle.Flex;
            //_eventLabel.style.display = DisplayStyle.None;
        }

        private void CreateEventField()
        {
            var n = node as EventNode;
            _eventField = new ObjectField
            {
                objectType = typeof(DialogueEvent),
                style =
                {
                    minWidth = 90,
                    height = 20,
                    left = -8,
                    alignSelf = Align.Center,
                    backgroundColor = new StyleColor(new Color32(30, 30, 30, 255))
                }
            };
            if (node == null) return;
            _eventField.RegisterValueChangedCallback(evt => { n.dialogueEvent = (DialogueEvent)evt.newValue; });

            _eventField.value = n.dialogueEvent;
            _eventBox.Add(_eventField);
        }

        //Callbacks 

        protected override void OnValuesChanged()
        {
            if (node == null) return;
            
            var n = node as EventNode;
            if (n == null) return;
            
            //Time
            _timeField?.SetValueWithoutNotify(n.eventTime);
            
            _delayTimeField?.SetValueWithoutNotify(n.delayTime);

            //Event
            _eventField?.SetValueWithoutNotify(n.dialogueEvent);
        }

        public override void OnDestroy()
        {
            base.OnDestroy();

            DesuscribeActionToPort("Time", HideTimeField, ShowTimeField);
            DesuscribeActionToPort("Delay Time", HideDelayTimeField, ShowDelayTimeField);
            DesuscribeActionToPort("Event", HideEventField, ShowEventField);
        }
    }
}