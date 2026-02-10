#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Experimental.GraphView;
#endif

using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;


namespace Dialogue_System.Nodes
{
    public enum PortDirection
    {
        Input,
        Output
    }
    public enum PortCapacity
    {
        Single,
        Multi
    }
    
    public enum DState
    {
        Running,
        Failure,
        Success
    }
    
    public enum DebugState
    {
        Start,
        Update,
        StopCorrect,
        StopWrong
    }
    public struct NodePortTypes
    {
        public List<PortType> inputTypes;
        public List<PortType> outputTypes;
    }
    
    //Unicamente para gestionar el tipo de los puertos de flujo
    public class Flow { }

    public enum PortType
    {
        Flow,
        String,
        Bool,
        Character,
        DialogueEvent,
        Float,
        Int,
        Vector2,
        Vector3,
        Vector4,
        Color32
    }

    public enum NodeType
    {
        Flow,
        Input,
        Logic,
        Math
    }

    #region CustomData
    
    [Serializable] //Clase custom similar a GraphView.Edge sin ser de editor
    public class EdgeConnection
    {
        public SerializablePort output;
        public SerializablePort input;

        public void Reset()
        {
            output.Reset();
            input.Reset();
        }
        
#if UNITY_EDITOR
        public EdgeConnection(Edge edge)
        {
            var outputCapacity = edge.output.capacity switch
            {
                Port.Capacity.Single => PortCapacity.Single,
                Port.Capacity.Multi => PortCapacity.Multi,
                _ => PortCapacity.Single
            };
                
            var inputCapacity = edge.input.capacity switch
            {
                Port.Capacity.Single => PortCapacity.Single,
                Port.Capacity.Multi => PortCapacity.Multi,
                _ => PortCapacity.Single
            };
            
            output = new SerializablePort(edge.output.portName, new SerializableSystemType(edge.output.portType), PortDirection.Output, outputCapacity);
            input = new SerializablePort(edge.input.portName, new SerializableSystemType(edge.input.portType), PortDirection.Input, inputCapacity);
        }
#endif 
        public bool Equals(EdgeConnection other)
        {
            return other.output.Equals(output) && other.input.Equals(input);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(output, input);
        }
    }


    [Serializable] //Clase custom similar a GraphView.Port sin ser de editor
    public class SerializablePort
    {
        public string portName;
        public SerializableSystemType portType;
        public PortDirection direction;
        public PortCapacity capacity;

        public void Reset()
        {
            portName = "";
            portType = null;
        }

        public SerializablePort(string name, SerializableSystemType type, PortDirection dir, PortCapacity cap)
        {
            portName = name;
            portType = type;
            direction = dir;
            capacity = cap;
        }

#if UNITY_EDITOR
        public SerializablePort(Port port)
        {
            portName = port.portName;
            portType = new SerializableSystemType(port.portType);

            direction = port.direction switch
            {
                Direction.Input => PortDirection.Input,
                Direction.Output => PortDirection.Output,
                _ => PortDirection.Input
            };

            capacity = port.capacity switch
            {
                Port.Capacity.Single => PortCapacity.Single,
                Port.Capacity.Multi => PortCapacity.Multi,
                _ => PortCapacity.Single
            };
        }

        public static bool CompareCapacity(Port.Capacity a, PortCapacity b)
        {
            return a switch
            {
                Port.Capacity.Single when b == PortCapacity.Single => true,
                Port.Capacity.Multi when b == PortCapacity.Multi => true,
                _ => false
            };
        }

        public static bool CompareDirection(Direction a, PortDirection b)
        {
            return a switch
            {
                Direction.Input when b == PortDirection.Input => true,
                Direction.Output when b == PortDirection.Output => true,
                _ => false
            };
        }

        public bool CompareWithPort(Port port)
        {
            return port.portName == portName && new SerializableSystemType(port.portType) == portType && CompareDirection(port.direction, direction) &&
                   CompareCapacity(port.capacity, capacity);
        }
#endif
        public static bool operator ==(SerializablePort obj1, SerializablePort obj2)
        {
            return obj1.Equals(obj2);
        }

        public static bool operator !=(SerializablePort obj1, SerializablePort obj2)
        {
            return !obj1.Equals(obj2);
        }

        public bool Equals(SerializablePort other)
        {
            return other.portName == portName && other.portType == portType && other.capacity == capacity && other.direction == direction;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(portName, portType, capacity, direction);
        }
    }

    
    [Serializable]
    public class Connection
    {
        public Connection(Node n, SerializablePort p, EdgeConnection edge)
        {
        }

#if UNITY_EDITOR
        public Connection(Node n, Port p, EdgeConnection edge)
        {
        }

        public virtual void Reset()
        {
        }

        public virtual bool Equals(SingleConnection other)
        {
            return false;
        }

        public virtual bool Equals(MultiConnection other)
        {
            return false;
        }
#endif
    }

    [Serializable] //Clase custom similar a GraphView.Connection sin ser de editor
    public class SingleConnection : Connection
    {
        public Node node;
        public SerializablePort port;
        public EdgeConnection connectionEdge;

        public SingleConnection(Node n, SerializablePort p, EdgeConnection edge) : base(n, p, edge)
        {
            node = n;
            port = p;
            connectionEdge = edge;
        }

#if UNITY_EDITOR
        public SingleConnection(Node n, Port p, EdgeConnection edge) : base(n, p, edge)
        {
            node = n;
            connectionEdge = edge;

            var direction = p.direction switch
            {
                Direction.Input => PortDirection.Input,
                Direction.Output => PortDirection.Output,
                _ => PortDirection.Input
            };

            var capacity = p.capacity switch
            {
                Port.Capacity.Single => PortCapacity.Single,
                Port.Capacity.Multi => PortCapacity.Multi,
                _ => PortCapacity.Single
            };

            port = new SerializablePort(p.portName, new SerializableSystemType(p.portType), direction, capacity);
        }

        public override void Reset()
        {
            node = null;
            connectionEdge.Reset();
        }

        public override bool Equals(SingleConnection other)
        {
            return other.node == node && other.connectionEdge.Equals(connectionEdge) && other.port.Equals(port);
        }
#endif
    }

    [Serializable] //Guarda una lista de SingleConnection
    public class MultiConnection : Connection
    {
        public SerializablePort sharedPort;
        public List<SingleConnection> connections;

        public MultiConnection(Node n, SerializablePort p, EdgeConnection edge) : base(n, p, edge)
        {
            sharedPort = p;
            connections = new List<SingleConnection>();
        }

#if UNITY_EDITOR
        public MultiConnection(Node n, Port p, EdgeConnection edge) : base(n, p, edge)
        {
            sharedPort = new SerializablePort(p);
            connections = new List<SingleConnection>();
        }

        public override void Reset()
        {
            connections = new List<SingleConnection>();
        }

        public override bool Equals(MultiConnection other)
        {
            var sameList = true;
            for (int i = 0; i < connections.Count; i++)
            {
                if (!other.connections[i].Equals(connections[i]))
                    sameList = false;
            }

            return sharedPort.Equals(other.sharedPort) && sameList;
        }
#endif
    }

    #endregion
    
    public abstract class Node : ScriptableObject
    {
        [ReadOnly] public DState state = DState.Running;
        [ReadOnly] public DebugState debugState = DebugState.Start;
        [HideInInspector] public DialogueContainer container;

        public bool _initialized;
        public bool showPrivateData;
        
        [SerializeReference] [ShowIf(nameof(showPrivateData)), /*ReadOnly*/] public List<Node> connectedNodes = new();
        [SerializeReference] [ShowIf(nameof(showPrivateData)), /*ReadOnly*/] public Connection[] ports;
        
        [HideInInspector] public bool started;
        [HideInInspector] public string guid;
        [SerializeReference] [ShowIf(nameof(showPrivateData)), /*ReadOnly*/] public Vector2 position;

        public Action onValuesChanged;

        #region Logic

        public void Update()
        {
            if(!started)
            {
                debugState = DebugState.Start;
                state = DState.Running;
                OnStart();
                started = true;
            }

            switch (state)
            {
                case DState.Running:
                {
                    debugState = DebugState.Update;
                    
                    OnUpdate();
                    return;
                }
                case DState.Failure:
                {
                    debugState = DebugState.StopWrong;
                    
                    OnStop();
                    started = false;
                    return;
                }
                case DState.Success:
                {
                    SetSuccess();
                    return;
                }
                default: return;
            }
        }

        protected void SetSuccess()
        {
            debugState = DebugState.StopCorrect;
            state = DState.Success;
                    
            OnStop();
            started = false;
        }
        
        protected abstract void OnStart();
        protected abstract void OnStop();
        protected abstract void OnUpdate();

        #endregion

        #region Get Connection

        public virtual Node GetCorrectOutput()
        {
            return null;
        }
        
        public List<Connection> GetConnection(PortDirection direction)
        {
            var list = new List<Connection>();
            
            foreach (var connection in ports)
            {
                switch (connection)
                {
                    case SingleConnection singleConnection:
                    {
                        if (singleConnection.port.direction == direction)
                        {
                            list.Add(singleConnection);
                        }

                        break;
                    }
                    case MultiConnection multiConnection:
                    {
                        bool compatible = multiConnection.sharedPort.direction == direction;
                        if (compatible) list.Add(multiConnection);
                        break;
                    }
                }
            }

            return list;
        }
        public List<Connection> GetConnection(Type type)
        {
            var list = new List<Connection>();
            foreach (var connection in ports)
            {
                switch (connection)
                {
                    case SingleConnection singleConnection:
                    {
                        if (singleConnection.port.portType == new SerializableSystemType(type))
                        {
                            list.Add(singleConnection);
                        }

                        break;
                    }
                    case MultiConnection multiConnection:
                    {
                        var compatible = multiConnection.connections.All(connection => connection.port.portType == new SerializableSystemType(type));
                        if (compatible) list.Add(multiConnection);
                        break;
                    }
                }
            }

            return list;
        }
        
        
        public List<Connection> GetInputs()
        {
            var connections = GetConnection(PortDirection.Input, typeof(Flow));

            var checkedConnections = new List<Connection>();
            
            foreach (var connection in connections.Where(connection => connection != null))
            {
                if (connection is SingleConnection singleConnection)
                {
                    if (singleConnection.node == null) continue;
                    checkedConnections.Add(connection);
                }
                else if (connection is MultiConnection multiConnection)
                {
                    if (multiConnection.connections.Count <= 0) continue;

                    if (multiConnection.connections.Any(sConnection => sConnection.node != null))
                        checkedConnections.Add(multiConnection);
                }
            }

            return checkedConnections;
        }
        
        public List<Connection> GetConnection(PortDirection direction, Type type)
        {
            var list = new List<Connection>();
            foreach (var connection in ports)
            {
                switch (connection)
                {
                    case SingleConnection singleConnection:
                    {
                        if (singleConnection.port.portType == new SerializableSystemType(type) && singleConnection.port.direction == direction)
                        {
                            list.Add(singleConnection);
                        }

                        break;
                    }
                    case MultiConnection multiConnection:
                    {
                        if (multiConnection.sharedPort.direction == direction && multiConnection.sharedPort.portType == new SerializableSystemType(type))
                        { 
                            list.Add(multiConnection);
                        }
                        break;
                    }
                }
            }

            return list;
        }
        public List<Connection> GetConnection(PortDirection direction, Type type, Node targetNode)
        {
            var list = new List<Connection>();
            foreach (var c in ports)
            {
                if (c is SingleConnection singleConnection)
                {
                    if (singleConnection.port.portType == new SerializableSystemType(type) && singleConnection.port.direction == direction &&
                        singleConnection.node == targetNode)
                    {
                        list.Add(singleConnection);
                    }
                }
                else if (c is MultiConnection multiConnection)
                {
                    foreach (var connection in multiConnection.connections)
                    {
                        if (multiConnection.sharedPort.portType == new SerializableSystemType(type) && multiConnection.sharedPort.direction == direction &&
                            connection.node == targetNode)
                        {
                            list.Add(connection);
                        }
                    }
                }
            }

            return list;
        }

        [Button]
        public void GetConnectedNodes()
        {
            connectedNodes = new List<Node>();

            foreach (var port in ports)
            {
                switch (port)
                {
                    case SingleConnection singleConnection:
                    {
                        if (singleConnection.node != null)
                        {
                            connectedNodes.Add(singleConnection.node);
                        }
                        
                        break;
                    }
                    case MultiConnection multiConnection:
                    {
                        foreach (var sConnection in multiConnection.connections)
                        {
                            if (sConnection.node == null) continue;
                            
                            connectedNodes.Add(sConnection.node);
                        }
                        
                        break;
                    }
                }
            }
        }

        #endregion
        
        public void Clone(Node node)
        {
            CloneNode(node);
            onValuesChanged?.Invoke();
            
            showPrivateData = node.showPrivateData;
        }
        protected abstract void CloneNode(Node node);
        
        #region Editor
#if UNITY_EDITOR

        #region Connection Managers

        public void SetConnection(SingleConnection connection)
        {
            if (ports == null)
            {
                Debug.Log("No hay conexiones");
                return;
            }
            
            for (var i = 0; i < ports.Length; i++)
            {
                //Comparamos los puertos y si coinciden se asignan los valores de la conexión al puerto correspondiente
                if (ports[i] is SingleConnection singleConnectionPort)
                {
                    if (connection.port == singleConnectionPort.port)
                    {
                        ports[i] = connection;
                        return;
                    }
                }
                else if (ports[i] is MultiConnection multiConnectionPort)
                {
                    if (connection.port == multiConnectionPort.sharedPort)
                    {
                        multiConnectionPort.connections.Add(connection);
                        ports[i] = multiConnectionPort;
                    }
                }
            }
        }
        
        public void RemoveConnection(SingleConnection connection)
        {
            for (var i = 0; i < ports.Length; i++)
            {
                if(ports[i] is SingleConnection singleConnectionPort)
                {
                    if (connection.node == singleConnectionPort.node)
                    {
                        ports[i] = new SingleConnection(null, singleConnectionPort.port, null);
                        return;
                    }
                }
                else if(ports[i] is MultiConnection multiConnectionPort)
                {
                    for (int j = 0; j < multiConnectionPort.connections.Count; j++)
                    {
                        if (connection.node == multiConnectionPort.connections[j].node)
                        {
                            multiConnectionPort.connections.RemoveAt(j);
                            ports[i] = multiConnectionPort;
                            break;
                        }
                    }
                }
            }
        }

        public void SetupConnections(List<Port> portsToCreate, bool bypassInitialized = false)
        {
            if(!bypassInitialized) if (_initialized) return;

            ports = new Connection[portsToCreate.Count];

            for (var i = 0; i < portsToCreate.Count; i++)
            {
                var port = portsToCreate[i];
                switch (port.capacity)
                {
                    case Port.Capacity.Single:
                        ports[i] = new SingleConnection(null, port, null);
                        break;
                    case Port.Capacity.Multi:
                        ports[i] = new MultiConnection(null, port, null);
                        break;
                }
            }
            
            _initialized = true;
        }

        #endregion

        protected virtual void OnValidate()
        {
            onValuesChanged?.Invoke();
        }
#endif

        #endregion
    }
}
