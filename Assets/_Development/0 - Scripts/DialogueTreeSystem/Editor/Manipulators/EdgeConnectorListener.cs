using System.Collections.Generic;
using Dialogue_System.Editor.Windows;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace Dialogue_System.Editor.Manipulators
{
    public class EdgeConnectorListener : IEdgeConnectorListener
    {
        private GraphViewChange _graphViewChange;
        private List<Edge> _edgesToCreate;
        private List<GraphElement> _edgesToDelete;
        private GraphView _view;

        public EdgeConnectorListener()
        {
            _edgesToCreate = new List<Edge>();
            _edgesToDelete = new List<GraphElement>();
            _graphViewChange.edgesToCreate = _edgesToCreate;
        }

        //Accion que se llama cuando se suelta la conexion fuera de un puerto
        public void OnDropOutsidePort(Edge edge, Vector2 position)
        {
            //ResetNode las listas del graphview
            _edgesToCreate.Clear();
            _edgesToDelete.Clear();

            //Crar una ventana de busqueda de nodos
            var searchWindow = ScriptableObject.CreateInstance<NodeSearchWindow>();
            
            //Coger el puerto del que sale la conexión y asignarlo a la ventana de busqueda
            if (edge.input != null)
            {
                searchWindow.port = edge.input;
            }
            else if (edge.output != null)
            {
                searchWindow.port = edge.output;
            }
            
            searchWindow.Configure(DialogueView.instance);
            SearchWindow.Open(new SearchWindowContext(GUIUtility.GUIToScreenPoint(Event.current.mousePosition)), searchWindow);
        }

        //Logica normal al soltarlo en un puerto
        public void OnDrop(GraphView graphView, Edge edge)
        {
            _edgesToCreate.Clear();
            _edgesToCreate.Add(edge);
            _edgesToDelete.Clear();
            
            if (edge.input.capacity == Port.Capacity.Single)
            {
                foreach (var connection in edge.input.connections)
                {
                    if (connection != edge)
                        _edgesToDelete.Add(connection);
                }
            }

            if (edge.output.capacity == Port.Capacity.Single)
            {
                foreach (var connection in edge.output.connections)
                {
                    if (connection != edge)
                        _edgesToDelete.Add(connection);
                }
            }

            if (_edgesToDelete.Count > 0)
                graphView.DeleteElements(_edgesToDelete);
            
            var edgesToCreate = _edgesToCreate;
            
            if (graphView.graphViewChanged != null)
                edgesToCreate = graphView.graphViewChanged(_graphViewChange).edgesToCreate;
            
            foreach (var edge1 in edgesToCreate)
            {
                graphView.AddElement(edge1);
                edge.input.Connect(edge1);
                edge.output.Connect(edge1);
            }
        }
    }
}