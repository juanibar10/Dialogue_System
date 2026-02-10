using System;
using UnityEngine;
using UnityEngine.UIElements;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;

namespace Dialogue_System.Editor.Manipulators
{
    //Hereda de port para añadir funcionalidades
    public class CustomPort : Port
    {
        public Action<Port, Edge> OnConnect;
        public Action<Port, Edge> OnDisconnect;

        protected CustomPort(Orientation portOrientation, Direction portDirection, Capacity portCapacity, Type type) : base(portOrientation, portDirection,
            portCapacity, type) { }

        //Se llama cuando se hace una conexion al puerto
        public override void Connect(Edge edge)
        {
            base.Connect(edge);
            OnConnect?.Invoke(this, edge);
        }
 
        //Se llama cuando se hace una desconexion al puerto
        public override void Disconnect(Edge edge)
        {
            base.Disconnect(edge);
            OnDisconnect?.Invoke(this, edge);
        }
 
        //Desconecta todas las conexiones
        public override void DisconnectAll()
        {
            base.DisconnectAll();
            OnDisconnect?.Invoke(this, null);
        }

        //Esconde el label
        public void RemoveLabel()
        {
            //Busca el label entre todos los hijos
            var portLabel = this.Q<Label>();

            portLabel.text = "";
            portLabel.style.width = 0;
            style.paddingRight = 0;
        }
        
        //Setea el color del puerto dependiendo el tipo del puerto
        public void SetColorByType()
        {
            if (portType == typeof(string))
            {
                portColor = new Color32(175, 96, 255, 255);
            }
            else if (portType == typeof(float) || portType == typeof(int))
            {
                portColor = new Color32(66, 237, 255, 255);
            }
            else if (portType == typeof(bool))
            {
                portColor = new Color32(255, 76, 62, 255);
            }
            else if (portType == typeof(Character))
            {
                portColor = new Color32(215, 150, 100, 255);
            }
            else if (portType == typeof(DialogueEvent))
            {
                portColor = new Color32(255, 240, 85, 255);
            }
            else if (portType == typeof(Flow))
            {
                portColor = Color.white;
            }
            else if (portType == typeof(Color32))
            {
                portColor = new Color32(211, 165, 136, 255);
            }
            else if (DialogueDatabase.GetVariableFromType(portType) == VariableType.Vector)
            {
                portColor = new Color32(80,80, 80, 255);
            }
        }

        public static Color32 GetColorByType(Type t)
        {
            
            if (t == typeof(string))
            {
                return new Color32(175, 96, 255, 255);
            }

            if (t == typeof(float) || t == typeof(int))
            {
                return new Color32(66, 237, 255, 255);
            }

            if (t == typeof(bool))
            {
                return new Color32(255, 76, 62, 255);
            }
            if (t == typeof(Character))
            {
                return new Color32(215, 150, 100, 255);
            }
            if (t == typeof(DialogueEvent))
            {
                return new Color32(255, 240, 85, 255);
            }
            if (t == typeof(Flow))
            {
                return Color.white;
            }
            if (t == typeof(Color32))
            {
                return new Color32(211, 165, 136, 255);
            }
            if (DialogueDatabase.GetVariableFromType(t) == VariableType.Vector)
            {
                return new Color32(80,80, 80, 255);
            }

            return new Color32();
        }
        
        //Creacion de un puerto
        public static CustomPort InstantiatePort<TEdge>(Orientation orientation, Direction direction, Capacity capacity, Type type) where TEdge : Edge, new()
        {
            //Generar un listener custom para detectar cuando se suelta una conxeion en el vacio
            var listener = new EdgeConnectorListener();
            var port = new CustomPort(orientation, direction, capacity, type)
            {
                m_EdgeConnector = new EdgeConnector<TEdge>(listener)
            };
            
            //Se añade el manipulador
            port.AddManipulator(port.m_EdgeConnector);
            return port;
        }
    }
}