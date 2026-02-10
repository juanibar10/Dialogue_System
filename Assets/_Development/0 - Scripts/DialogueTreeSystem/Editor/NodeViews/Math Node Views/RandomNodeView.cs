using System.Collections.Generic;
using System.Linq;
using Dialogue_System;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using DialogueSystem.Nodes.Logic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class RandomNodeView : BidirectionNodeView
    {
        private EnumField _enumField;
        
        public RandomNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Random";
            GeneratePorts();
            nodeType = NodeType.Math;
            
            if (node == null) return;
            
            var n = node as RandomNode;
            ShowValidPorts(n.type);
            
            _enumField = new EnumField();
            _enumField.Init(n.type);
            _enumField.RegisterValueChangedCallback(evt =>
            {
                n.type = (RandomType)evt.newValue;
                ShowValidPorts(n.type);
            });

            mainContainer.Add(_enumField);
        }
        
        private void ShowValidPorts(RandomType type)
        {
            var valuePortList = GetPort("Min");
            foreach (var port in valuePortList)
            {
                if (port.portType == DialogueDatabase.GetTypeFromRandom(type))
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
            
            var targetValuePortList = GetPort("Max");
            foreach (var port in targetValuePortList)
            {
                if (port.portType == DialogueDatabase.GetTypeFromRandom(type))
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
            
            var outputPortList = GetPort("Output");
            foreach (var port in outputPortList)
            {
                if (port.portType == DialogueDatabase.GetTypeFromRandom(type))
                    port.style.display = DisplayStyle.Flex;
                else
                {
                    port.style.display = DisplayStyle.None;

                    var connections = port.connections.ToList();
                    if (connections.Count <= 0) continue;

                    foreach (var edge in connections)
                    {
                        var outputPort = edge.output;
                        
                        outputPort.Disconnect(edge);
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
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(bool));
            
            CreatePort("Min", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(Color32));
            CreatePort("Max", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(Color32));
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Color32));
            
            CreatePort("Min", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(float));
            CreatePort("Max", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(float));
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(float));
            
            CreatePort("Min", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(Vector4));
            CreatePort("Max", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(Vector4));
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Vector4));
        }

        protected override void OnPortConnection(Port port, Edge edge)
        {
            var type = DialogueDatabase.GetRandomFromType(port.portType);
            if (node == null) return;
            
            var n = node as RandomNode;
            n.type = type;
            
            OnValuesChanged();
            ShowValidPorts(type);
        }
        
        protected override void OnValuesChanged()
        {
            if (node == null) return;
            
            var n = node as RandomNode;
            if (_enumField != null) _enumField.value = n.type;
        }
    }
}