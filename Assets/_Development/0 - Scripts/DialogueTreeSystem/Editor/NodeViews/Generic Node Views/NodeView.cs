using System;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System;
using Dialogue_System.Editor.Manipulators;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public abstract class NodeView : UnityEditor.Experimental.GraphView.Node
    {
        protected List<VariableConfig> variableConfigs = new List<VariableConfig>();
        public DialogueView _graphView;
        
        public Action<NodeView> OnNodeSelected;

        //Puertos del nodo
        public List<CustomPort> ports = new();
        
        //Scriptable object del nodo
        public Node node;

        public NodeType nodeType;
        public NodePortTypes nodePortTypes;
        public Action onNodeAddedToView;

        protected NodeView(Node node, DialogueView view)
        {
            this.node = node;
            _graphView = view;
            
            if(node != null) title = node.name;
            
            if(node != null) viewDataKey = node.guid;
            
            mainContainer.style.backgroundColor = (Color)new Color32(35, 35, 35, 255);
            if(node != null) node.onValuesChanged += OnValuesChanged;

            //this.AddManipulator(new DoubleClickable(_ => { ShowConnectionsCount(); }));

            EditorApplication.delayCall += SetupNodeConnections;
        }

        public void SetupNodeConnections()
        {
            if(node == null)return;
            if (node.ports != null) return;
            
            var nodePorts = ports.Cast<Port>().ToList();
            node.SetupConnections(nodePorts);
            
            EditorApplication.delayCall -= SetupNodeConnections;
        }

        public void ShowConnectionsCount()
        {
            foreach (var port in ports)
            {
                if (!port.connections.Any()) continue;
                Debug.Log($"{port.portName}: {port.connections.Count()}");
            }
        }
        
        public override void SetPosition(Rect newPos)
        {
            base.SetPosition(newPos);

            if (node == null) return;

            var recordName = "Change Position of " + node.name;
            Undo.RecordObject(node, recordName);
            
            node.position.x = newPos.xMin;
            node.position.y = newPos.yMin;

            EditorUtility.SetDirty(node);
        }


        #region Generación de Puertos

        //Se sobrescribren en las clases hijas
        protected virtual void GeneratePorts() { }
        protected virtual void GeneratePorts(Port.Capacity portCapacity, Type type) { }
        protected virtual void GeneratePorts(Port.Capacity inputCapacity, Port.Capacity outputCapacity, Type inputType, Type outputType) { }
        protected virtual void GeneratePorts(string inputName, string outputName, Port.Capacity inputCapacity, Port.Capacity outputCapacity, Type inputType, Type outputType) { }
        
        
        //Crea un puerto y lo añade a la lista de puertos del nodo
        protected void CreatePort(string portName, VisualElement parent, Orientation portOrientation, Direction portDirection,
            Port.Capacity portCapacity, Type type)
        {
            nodePortTypes.inputTypes ??= new List<PortType>();
            nodePortTypes.outputTypes ??= new List<PortType>();
            
            if (portDirection == Direction.Input) nodePortTypes.inputTypes.Add(NodeSearchWindow.TypeToPortType(type));
            else  nodePortTypes.outputTypes.Add(NodeSearchWindow.TypeToPortType(type));
             
            var port = CustomPort.InstantiatePort<Edge>(portOrientation, portDirection, portCapacity, type);
            port.SetColorByType();
            port.portName = portName;
            parent.Add(port);

            port.OnConnect += OnPortConnection;
            port.OnDisconnect += OnPortDisconnection;

            ports.Add(port);
        }

        #endregion

        #region GetPorts
        public CustomPort GetInputPort()
        {
            foreach (var port in ports)
            {
                if (port.portType == typeof(Flow) &&  port.direction == Direction.Input)
                {
                    return port;
                }
            }

            return null;
        }
        public CustomPort GetOutputPort()
        {
            foreach (var port in ports)
            {
                if (port.portType == typeof(Flow) &&  port.direction == Direction.Output)
                {
                    return port;
                }
            }

            return null;
        }

        public CustomPort GetPortBySerializablePort(SerializablePort port)
        {
            foreach (var p in ports)
            {
                if (port.CompareWithPort(p))
                {
                    return p;
                }
            }

            return null;
        }

        public List<CustomPort> GetPort(string portName)
        {
            var list = new List<CustomPort>();
            foreach (var c in ports)
            {
                if (c.portName == portName)
                {
                    list.Add(c);
                }
            }

            return list;
        }
        public List<CustomPort> GetPort(Direction direction)
        {
            var list = new List<CustomPort>();
            foreach (var c in ports)
            {
                if (c.direction == direction)
                {
                    list.Add(c);
                }
            }

            return list;
        }
        public List<CustomPort> GetPort(Type t)
        {
            var type = DialogueDatabase.GetVariableFromType(t);
            var list = new List<CustomPort>();
            foreach (var c in ports)
            {
                var cType = DialogueDatabase.GetVariableFromType(c.portType);
                
                if (cType == type)
                {
                    list.Add(c);
                }
            }

            return list;
        }
        public List<CustomPort> GetPort(Direction direction, Type t)
        {
            var colorType = CustomPort.GetColorByType(t);
            var list = new List<CustomPort>();
            
            foreach (var c in ports)
            {
                var cColor = CustomPort.GetColorByType(c.portType);

                if (!CompareColor32(colorType, cColor) || c.direction != direction) continue;
                list.Add(c);
            }

            return list;
        }

        public bool CompareColor32(Color32 a, Color32 b)
        {
            return a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
        }

        #endregion

        #region Eventos
        
        protected virtual void OnValuesChanged(){ }
        public override void OnSelected()
        {
            base.OnSelected();
            OnNodeSelected.Invoke(OnNodeSelected != null ? this : null);
        }

        protected virtual void OnPortConnection(Port port, Edge edge)
        {
            //Debug.Log($"{edge.output.node.name} se ha conectado a {node.name} en el puerto {port.portName} desde el puerto {edge.output.portName}");
        }
        
        protected virtual  void OnPortDisconnection(Port port, Edge edge)
        {
            //Debug.Log($"{edge.output.node.name} se ha desconectado a {node.name} en el puerto {port.portName} desde el puerto {edge.output.portName}");
        }


        public virtual void OnDestroy()
        {
            node.onValuesChanged -= OnValuesChanged;

            foreach (var port in ports)
            {
                if (port.direction == Direction.Input)
                {
                    port.OnConnect -= OnPortConnection;
                    port.OnDisconnect -= OnPortDisconnection;
                }
            }
        }

        #endregion

        #region Sucribers & Unsuscribers
        
        protected void SuscribeActionToPort(string portName, Action<Port, Edge> connectAction, Action<Port, Edge> disconnectAction)
        {
            var portList = GetPort(portName);
            if (portList.Count <= 0) return;

            var port = portList[0];

            port.OnConnect += connectAction;
            port.OnDisconnect += disconnectAction;
        }

        protected void SuscribeActionToPort(string portName, List<Action<Port, Edge>> connectActions, List<Action<Port, Edge>> disconnectActions)
        {
            if (connectActions.Count == 0 || disconnectActions.Count == 0) return;

            var port = GetPort(portName)[0];

            foreach (var connectAction in connectActions)
            {
                port.OnConnect += connectAction;
            }

            foreach (var disconnectAction in disconnectActions)
            {
                port.OnDisconnect += disconnectAction;
            }
        }

        protected void DesuscribeActionToPort(string portName, Action<Port, Edge> connectAction, Action<Port, Edge> disconnectAction)
        {
            var portList = GetPort(portName);
            if (portList.Count <= 0) return;

            var port = portList[0];
            
           port.OnConnect -= connectAction;
           port.OnDisconnect -= disconnectAction;
        }

        protected void DesuscribeActionToPort(string portName, List<Action<Port, Edge>> connectActions, List<Action<Port, Edge>> disconnectActions)
        {
            if (connectActions.Count == 0 || disconnectActions.Count == 0) return;

            var port = GetPort(portName)[0];

            foreach (var connectAction in connectActions)
            {
                port.OnConnect -= connectAction;
            }

            foreach (var disconnectAction in disconnectActions)
            {
                port.OnDisconnect -= disconnectAction;
            }
        }

        #endregion


        public List<VariableConfig> GetVariableConfigs()
        {
            return variableConfigs;
        }

        public bool MatchNodePortType(Direction direction, PortType type)
        {
            switch (direction)
            {
                case Direction.Input:
                {
                    if (nodePortTypes.outputTypes != null)
                        return nodePortTypes.outputTypes.Contains(type);
                    break;
                }
                case Direction.Output:
                {
                    if (nodePortTypes.inputTypes != null)
                        return nodePortTypes.inputTypes.Contains(type);
                    break;
                }
            }

            return false;
        }

        public bool MatchNodeType(NodeType type)
        {
            return nodeType == type;
        }
    }
}