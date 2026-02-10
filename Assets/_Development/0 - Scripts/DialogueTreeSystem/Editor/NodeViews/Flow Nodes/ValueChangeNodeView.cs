using System.Collections.Generic;
using System.Linq;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using DialogueSystem.Editor.NodeViews;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace Dialogue_System.Editor
{
    public class ValueChangeNodeView : BidirectionNodeView
    {
        private EnumField _enumField;
        
        public ValueChangeNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Value Change";
            nodeType = NodeType.Flow;

            GeneratePorts();

            if (node == null) return;

            
            var n = node as ValueChangeNode;
            ShowValidPorts(n.type);
            
            _enumField = new EnumField();
            _enumField.Init(n.type);
            _enumField.RegisterValueChangedCallback(evt =>
            {
                n.type = (VariableType)evt.newValue;
                ShowValidPorts(n.type);
            });

            mainContainer.Add(_enumField);
        }

        protected override void OnPortConnection(Port port, Edge edge)
        {
            var type = DialogueDatabase.GetVariableFromType(port.portType);
            if (node == null) return;
            
            var n = node as ValueChangeNode;
            n.type = type;
            OnValuesChanged();
            ShowValidPorts(type);
        }

        private void ShowValidPorts(VariableType type)
        {
            var valuePortList = GetPort("Value");
            foreach (var port in valuePortList)
            {
                if (port.portType == DialogueDatabase.GetTypeFromVariable(type))
                {
                    port.style.display = DisplayStyle.Flex;
                }
                else
                {
                    port.style.display = DisplayStyle.None;

                    var connections = port.connections.ToList();
                    if (connections.Count <= 0) continue;

                    foreach (var edge in connections)
                    {
                        var inputPort = edge.input;
                        
                        inputPort.Disconnect(edge);
                        port.DisconnectAll();
                        
                        _graphView.DeleteElements(new List<GraphElement>
                        {
                            edge
                        });
                    }
                }
            }
            
            var targetValuePortList = GetPort("Target Value");
            foreach (var port in targetValuePortList)
            {
                if (port.portType == DialogueDatabase.GetTypeFromVariable(type))
                    port.style.display = DisplayStyle.Flex;
                else
                {
                    port.style.display = DisplayStyle.None;

                    var connections = port.connections.ToList();
                    if (connections.Count <= 0) continue;

                    foreach (var edge in connections)
                    {
                        var inputPort = edge.input;
                        
                        inputPort.Disconnect(edge);
                        port.DisconnectAll();
                        
                        _graphView.DeleteElements(new List<GraphElement>
                        {
                            edge
                        });
                    }
                }
            }
        }


        protected override void GeneratePorts()
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Multi,
               typeof(Flow));
            
            CreatePort("Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(bool));
            CreatePort("Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(Color32));
            CreatePort("Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(float));
            CreatePort("Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(string));
            CreatePort("Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(Vector4));
            
            CreatePort("Target Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(bool));
            CreatePort("Target Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(Color32));
            CreatePort("Target Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(float));
            CreatePort("Target Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(string));
            CreatePort("Target Value", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single,
                typeof(Vector4));

            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single,
                typeof(Flow));
        }
        
        protected override void OnValuesChanged()
        {
            if (node == null) return;
            
            var n = node as ValueChangeNode;
            if (_enumField != null) _enumField.value = n.type;
        }
    }
}