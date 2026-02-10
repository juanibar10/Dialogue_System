using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Dialogue_System.Editor.Manipulators;
using Dialogue_System.Nodes;
using DialogueSystem.Editor.NodeViews;
using Unity.EditorCoroutines.Editor;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

using Node = Dialogue_System.Nodes.Node;
using Object = UnityEngine.Object;

namespace Dialogue_System.Editor.Windows
{
    public class DialogueView : GraphView
    {
        public new class UxmlFactory : UxmlFactory<DialogueView, UxmlTraits>{}

        public static DialogueView instance;
        public Action<NodeView> onNodeSelected;
        public Action<NodeView> onNodeCreated;

        private NodeSearchWindow _searchWindow;
        private DialogueContainer _dialogue;
        private DialogueDatabase _database;
        private MiniMap _miniMap;

        public DialogueSystemWindow window;

        public Action onNodeDestroyFromView;

        private bool _isPopulatingView = false;
        private List<Node> _nodesToProcess = new();
        public DialogueView(bool fakeView = false)
        {
            if (fakeView) return;
            
            Constructor();
        }

        public DialogueView()
        {
            Constructor();
        }

        private void Constructor()
        {
            instance = this;
            
            Insert(0, new GridBackground());

            this.AddManipulator(new ContentZoomer());
            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            
            var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/_Development/0 - Scripts/DialogueTreeSystem/Editor/Windows/DialogueSystemWindow.uss");
            styleSheets.Add(styleSheet);

            
            AddSearchWindow();
            AddMiniMap();
            AddMiniMapStyle();
            
            serializeGraphElements += CutCopyOperation;
            unserializeAndPaste += PasteOperation;
        }

        private void PasteOperation(string operationName, string data)
        {
            ClearSelection();

            var elementIDs = data.Split(',');
            var originalToDuplicate = new Dictionary<Node, NodeView>();
            var connectionsMade = new HashSet<Tuple<string, string>>();

            // First, duplicate nodes
            foreach (var id in elementIDs)
            {
                if (FindElementByID(id) is not NodeView originalNodeView) continue;
                if (originalNodeView is RootNodeView) continue;

                var duplicateNode = CreateNode(originalNodeView.node.GetType(),
                    originalNodeView.node.position + new Vector2(0, 20));
                var duplicateNodeView = FindNodeView(duplicateNode);

                duplicateNodeView.viewDataKey = Guid.NewGuid().ToString();
                duplicateNodeView.SetupNodeConnections();
                duplicateNode.Clone(originalNodeView.node);

                EditorUtility.SetDirty(duplicateNode);

                originalToDuplicate.Add(originalNodeView.node, duplicateNodeView);
            }

            // Then, reconnect nodes based on original connections
            foreach (var (originalNode, duplicateNodeView) in originalToDuplicate)
            {
                var connections = originalNode.ports
                    .OfType<SingleConnection>() // Select only SingleConnection instances
                    .Where(sc => sc.port.direction == PortDirection.Output) // Filter for Output direction
                    .Concat(originalNode.ports
                        .OfType<MultiConnection>() // Select only MultiConnection instances
                        .SelectMany(mc => mc.connections) // Flatten the list of connections
                        .Where(sc => sc.port.direction == PortDirection.Output)) // Filter for Output direction
                    .ToList();

                foreach (var conn in connections)
                {
                    var node = conn.node;
                    var edge = conn.connectionEdge;

                    if (node == null || !originalToDuplicate.TryGetValue(node, out var targetNodeView)) continue;

                    var startPortName = edge.output.portName;
                    var endPortName = edge.input.portName;

                    var startPort = duplicateNodeView.GetPort(startPortName).FirstOrDefault();
                    var endPort = targetNodeView.GetPort(endPortName).FirstOrDefault();

                    var connectionKey = Tuple.Create(startPort?.viewDataKey, endPort?.viewDataKey);
                    if (startPort == null || endPort == null || connectionsMade.Contains(connectionKey)) continue;

                    MakeConnection(startPort, endPort);
                    connectionsMade.Add(connectionKey);
                }
            }

            // Select the newly created nodes
            foreach (var nodeView in originalToDuplicate.Values)
            {
                AddToSelection(nodeView);
            }
        }

        private VisualElement FindElementByID(string id)
        {
            var elements = this.Query<VisualElement>().ToList();
            return elements.FirstOrDefault(element => element.viewDataKey == id);
        }
        private static string CutCopyOperation(IEnumerable<GraphElement> elements)
        {
            var serializedElements = elements.Select(element => element.viewDataKey).ToList();
            return string.Join(",", serializedElements);
        }

        public void StartPopulatingView(DialogueContainer dialogue, DialogueDatabase database)
        {
            if (_isPopulatingView)
            {
                _isPopulatingView = false;
            }
            
            _dialogue = dialogue;
            _database = database;
            _miniMap.visible = _dialogue.showMinimap;

            graphViewChanged -= OnGraphViewChanged;
            DeleteElements(graphElements);
            graphViewChanged += OnGraphViewChanged;

            if (dialogue.rootNode == null)
            {
                dialogue.rootNode = dialogue.CreateNode(typeof(RootNode)) as RootNode;
                EditorUtility.SetDirty(dialogue);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
            
            _nodesToProcess = new List<Node>(dialogue.nodes);

            _isPopulatingView = true;
            EditorCoroutineUtility.StartCoroutine(ProcessNodeStep(), this);
        }
        private IEnumerator ProcessNodeStep()
        {
            while (_isPopulatingView && _nodesToProcess != null && _nodesToProcess.Count > 0)
            {
                var nodesToProcessThisFrame = Mathf.Min(_nodesToProcess.Count, 20); // Ajusta según sea necesario

                for (var i = 0; i < nodesToProcessThisFrame; i++)
                {
                    var n = _nodesToProcess[i];
                    var nView = CreateNodeView(n, n.position);

                    if (n is EmptyNode)
                    {
                        nView.AddManipulator(new DoubleClickable(_ => { RemoveEmptyNode(nView); }));
                    }
                }

                _nodesToProcess.RemoveRange(0, nodesToProcessThisFrame);

                // Pausa breve antes de continuar
                yield return new WaitForSecondsRealtime(0.0000001f);
            }

            FinalizePopulatingView();
        }
        private void FinalizePopulatingView()
        {
            _dialogue.nodes.ForEach(n =>
            {
                var children = _dialogue.GetChildren(n);
                children.ForEach(c =>
                {
                    SetConnections(c, n);
                });
            });
            
            void SetConnections(SingleConnection c, Node node)
            {
                var startNode = FindNodeView(node);
                var targetNode = FindNodeView(c.node);

                var outputPort = GetPortBySerializablePort(startNode, c.connectionEdge.output);
                var inputPort = GetPortBySerializablePort(targetNode, c.connectionEdge.input);

                if (inputPort == null || outputPort == null) return;
                
                var edge = outputPort.ConnectTo(inputPort);
                edge.AddManipulator(new DoubleClickable(evt =>
                {
                    OnDoubleClickEdge(edge, evt);
                }));
                AddElement(edge);
            }

            _isPopulatingView = false;
        }

        #region Minimap

        
        private void AddMiniMap()
        {
            _miniMap = new MiniMap
            {
                anchored = true,
                graphView = this,
                maxWidth = 200,
                maxHeight = 180
            };

            _miniMap.SetPosition(new Rect(15, 15, 200, 180));
            
            Add(_miniMap);
        }

        public void ToggleMinimap(bool value)
        {
            _miniMap.visible = value;
            
            if (_dialogue == null) return;
            _dialogue.showMinimap = value;
        }
        
        private void AddMiniMapStyle()
        {
            var backgroundColor = new StyleColor(new Color32(29, 29, 30, 255));
            var borderColor = new StyleColor(new Color32(51, 51, 51, 255));

            _miniMap.style.backgroundColor = backgroundColor;
            _miniMap.style.borderBottomColor = borderColor;
            _miniMap.style.borderTopColor = borderColor;
            _miniMap.style.borderLeftColor = borderColor;
            _miniMap.style.borderRightColor = borderColor;
        }

        #endregion
        
        #region Search Window
        
        public void AddSearchWindow()
        {
            _searchWindow = ScriptableObject.CreateInstance<NodeSearchWindow>();
            _searchWindow.Configure(this);
            nodeCreationRequest = context =>
                SearchWindow.Open(new SearchWindowContext(context.screenMousePosition), _searchWindow);
        }

        #endregion

        private void OnDoubleClickEdge(Edge edge, MouseDownEvent evt)
        {
            //Se crea el empty node
            var emptyNode = CreateNode(typeof(EmptyNode), evt.localMousePosition) as EmptyNode;
            var emptyNodeView = FindNodeView(emptyNode) as BidirectionNodeView;

            //Se buscan los otros dos nodos
            var outputNode = edge.output.node as NodeView;
            var inputNode = edge.input.node as NodeView;
            
            GetOutputPort(outputNode).Disconnect(edge);
            GetInputPort(inputNode).Disconnect(edge);
            
            //Create Left Edge
            var lefteEdge = edge.output.ConnectTo(emptyNodeView.GetInputPort());
            lefteEdge.AddManipulator(new DoubleClickable(downEvent =>
            {
                OnDoubleClickEdge(lefteEdge, downEvent);
            }));
            AddElement(lefteEdge);

            //Create Right Edge
            var rightEdge = emptyNodeView.GetOutputPort().ConnectTo(edge.input);
            rightEdge.AddManipulator(new DoubleClickable(downEvent =>
            {
                OnDoubleClickEdge(rightEdge, downEvent);
            }));
            AddElement(rightEdge);

            //Create connections
            DialogueContainer.AddChild(new SingleConnection(outputNode.node, lefteEdge.output, new EdgeConnection(lefteEdge)), emptyNode);
            DialogueContainer.AddChild(new SingleConnection(emptyNode, emptyNodeView.GetOutputPort(), new EdgeConnection(rightEdge)), inputNode.node);
            
            
            //Delete Old Edge
            RemoveElement(edge);
        }
        public void RemoveEmptyNode(NodeView nodeView)
        {
            var emptyNode = nodeView.node as EmptyNode;
            var emptyNodeView = nodeView as EmptyNodeView;

            var hasInput = emptyNodeView.GetInputPort().connections.ToList().Count > 0;
            var hasOutput = emptyNodeView.GetOutputPort().connections.ToList().Count > 0;
            

            var emptyNodeInput = emptyNode.GetConnection(PortDirection.Input, typeof(Flow))[0] as SingleConnection;
            var emptyNodeOutput = emptyNode.GetConnection(PortDirection.Output, typeof(Flow))[0] as SingleConnection;


            if (hasInput)
            {
                var parentNodeView = FindNodeView(emptyNodeInput.node);
                var pConnection = parentNodeView.node.GetConnection(PortDirection.Output, typeof(Flow), emptyNode)[0] as SingleConnection;
                parentNodeView.node.RemoveConnection(pConnection);
                
                var edgeLeft = emptyNodeView.GetInputPort().connections.ToList()[0];
                
                switch (parentNodeView)
                {
                    case OutputNodeView outputNodeView:
                        outputNodeView.GetOutputPort().Disconnect(edgeLeft);
                        break;
                    case BidirectionNodeView bidirectionNodeView:
                        bidirectionNodeView.GetOutputPort().Disconnect(edgeLeft);
                        break;
                }
                
                emptyNodeView.GetInputPort().DisconnectAll();
                RemoveElement(edgeLeft);
            }

            if (hasOutput)
            {
                var childNodeView = FindNodeView(emptyNodeOutput.node);
                var cConnection = childNodeView.node.GetConnection(PortDirection.Input, typeof(Flow), emptyNode)[0] as SingleConnection;
                childNodeView.node.RemoveConnection(cConnection);
            
                var edgeRight = emptyNodeView.GetOutputPort().connections.ToList()[0];
                
                switch (childNodeView)
                {
                    case InputNodeView inputNodeView:
                        inputNodeView.GetInputPort().Disconnect(edgeRight);
                        break;
                    case BidirectionNodeView bidirectionNodeView:
                        bidirectionNodeView.GetInputPort().Disconnect(edgeRight);
                        break;
                }
                
                emptyNodeView.GetOutputPort().DisconnectAll();
                RemoveElement(edgeRight);
            }

            emptyNodeView.OnDestroy();
            _dialogue.DeleteNode(emptyNode);
            RemoveElement(nodeView);


            if (hasInput && hasOutput)
            {
                var parentNodeView = FindNodeView(emptyNodeInput.node);
                var childNodeView = FindNodeView(emptyNodeOutput.node);
                
                var parentView = GetOutputPort(parentNodeView);
                var childView = GetInputPort(childNodeView);
                
                var edge = parentView.ConnectTo(childView);
                
                ParentFromEdge(edge);
                AddElement(edge);
            }
        }

        private static Port GetOutputPort(NodeView nodeView)
        {
            return nodeView switch
            {
                OutputNodeView outputNodeView => outputNodeView.GetOutputPort(),
                BidirectionNodeView bidirectionNodeView => bidirectionNodeView.GetOutputPort(),
                _ => null
            };
        }
        private static Port GetInputPort(NodeView nodeView)
        {
            return nodeView switch
            {
                InputNodeView inputNodeView => inputNodeView.GetInputPort(),
                BidirectionNodeView bidirectionNodeView => bidirectionNodeView.GetInputPort(),
                _ => null
            };
        }


        #region Events
        
        private GraphViewChange OnGraphViewChanged(GraphViewChange graphviewchange)
        {
            var nodesToRecord = new List<Object>();
            
            graphviewchange.elementsToRemove?.ForEach(elem =>
            {
                switch (elem)
                {
                    case NodeView nodeView:
                    {
                        var n = nodeView.node;
                        n.GetConnectedNodes();

                        var validNodes = n.connectedNodes.Where(node => !nodesToRecord.Contains(node)).ToList();
                        nodesToRecord.AddRange(validNodes);
                        
                        if(!nodesToRecord.Contains(n)) nodesToRecord.Add(n);
                        
                        break;
                    }
                }
            });
            
            if(nodesToRecord.Count > 0)
            {
                UndoDestroyNodes(graphviewchange, nodesToRecord);
            }
            else
            {
                UndoDestroyEdges(graphviewchange);
            }

            graphviewchange.edgesToCreate?.ForEach(ParentFromEdge);
            onNodeDestroyFromView?.Invoke();
            
            return graphviewchange;
        }

        private void UndoDestroyNodes(GraphViewChange graphviewchange, List<Object> nodesToRecord)
        {
            Undo.SetCurrentGroupName("Delete Nodes");
            Undo.RecordObjects(nodesToRecord.ToArray(), "Delete Nodes");
                
            graphviewchange.elementsToRemove?.ForEach(elem =>
            {
                switch (elem)
                {
                    case NodeView nodeView:
                    {
                        nodeView.OnDestroy();
                        _dialogue.DeleteNode(nodeView.node);
                        
                        break;
                    }
                    case Edge edge:
                    {
                        var parentView = edge.output.node as NodeView;
                        var childView = edge.input.node as NodeView;

                        DialogueContainer.RemoveChild(parentView?.node, new SingleConnection(childView?.node, edge.output, new EdgeConnection(edge)));

                        break;
                    }
                }
            });
            
            Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
        }

        private void UndoDestroyEdges(GraphViewChange graphviewchange)
        {
            graphviewchange.elementsToRemove?.ForEach(elem =>
            {
                switch (elem)
                {
                    case Edge edge:
                    {
                        var parentView = edge.output.node as NodeView;
                        var childView = edge.input.node as NodeView;
                            
                        var outputNode = parentView?.node;
                        var inputNode = childView?.node;

                        Undo.SetCurrentGroupName("Delete Edges");
                        Undo.RecordObject(outputNode, "Delete Edges");
                        Undo.RecordObject(inputNode, "Delete Edges");
                        
                        DialogueContainer.RemoveChild(parentView?.node, new SingleConnection(childView?.node, edge.output, new EdgeConnection(edge)));
                        break;
                    }
                }
            });   
                
            Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
        }
        
        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            return ports.ToList().Where(endPort =>
                endPort.direction != startPort.direction && endPort.node != startPort.node && (endPort.portColor == startPort.portColor || endPort.portType == startPort.portType)).ToList();
        }

        #endregion

        #region Create Node & NodeView

        public void OnUndoRedo()
        {
            // Realiza las actualizaciones necesarias después de un deshacer/rehacer
            window.OpenDialogueContainer(_dialogue);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        
        public Node CreateNode(Type type, Vector2 position, Port port = null)
        {
            if (_dialogue == null) return null;
            
            Undo.SetCurrentGroupName("Add " + type.Name);
            
            Undo.RecordObject(_dialogue, "Add " + type.Name);
            Undo.RecordObject(_database, "Add " + type.Name);
            
            var node = _dialogue.CreateNode(type);

            CreateNodeView(node, position, port);
            
            Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
            
            EditorUtility.SetDirty(_dialogue);
            EditorUtility.SetDirty(_database);
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return node;
        }
        
        private Dictionary<Type, ConstructorInfo> constructorCache = new();

        private NodeView CachedNodeViewConstruction(Node node, Type type)
        {
            if (constructorCache.TryGetValue(type, out var constructor))
            {
                return (NodeView)constructor?.Invoke(new object[] { node, this });
            }
            
            // Si el constructor no está en el caché, búscalo y agrégalo.
            constructor = type.GetConstructor(new[] { typeof(Node), typeof(DialogueView) });
            constructorCache[type] = constructor;

            // Utiliza el constructor (ya sea recién recuperado o del caché) para crear la instancia.
            return (NodeView)constructor?.Invoke(new object[] { node, this });
        }
        private NodeView CreateNodeView(Node node, Vector2 position, Port port = null)
        {
            var typeName = node.GetType().Name;
            typeName = typeName.Replace("Node", "");

            //Get type by classname
            var type = TypeFromName(typeName);
            
            //dynamic class constructor
            var nodeView = CachedNodeViewConstruction(node, type);
            
            nodeView.OnNodeSelected = onNodeSelected;

            nodeView.SetPosition(new Rect(position, nodeView.contentRect.size));
            
            if (port != null)
            {
                if (port.capacity == Port.Capacity.Single && port.connections.Any())
                {
                    var oldEdge = port.connections.ToList()[0];
                    port.DisconnectAll();
                            
                    var list = new List<GraphElement> { oldEdge };
                    DeleteElements(list);
                }

                nodeView.SetupNodeConnections();
                MakeConnection(nodeView, port);
            }

            onNodeCreated?.Invoke(nodeView);
            AddElement(nodeView);
            nodeView.onNodeAddedToView?.Invoke();

            return nodeView;
        }
        
        private void MakeConnection(NodeView nodeView, Port port)
        {
            var direction = port.direction == Direction.Input ? Direction.Output : Direction.Input;
            var targetCompatiblePorts = nodeView.GetPort(direction, port.portType);
                
            var targetPort = targetCompatiblePorts.FirstOrDefault();
            var edge = port.ConnectTo(targetPort);
                
            var connectedNode = (edge.output.node as NodeView)?.node;
            if(connectedNode != null) Undo.RecordObject(connectedNode, "Add " + nodeView.name);
                
            ParentFromEdge(edge);
            AddElement(edge);
        }
        private void MakeConnection(Port startPort, Port targetPort)
        {
            var edge = startPort.ConnectTo(targetPort);

            var nodeView = startPort.direction == Direction.Input ? edge.input.node as NodeView : edge.output.node as NodeView;
            var connectedNode = nodeView?.node;
            if(connectedNode != null) Undo.RecordObject(connectedNode, "Add " + nodeView.name);
                
            ParentFromEdge(edge);
            AddElement(edge);
        }
        
        #endregion

        #region Utils
        private static Port GetPortBySerializablePort(NodeView node, SerializablePort port)
        {
            return node?.GetPortBySerializablePort(port);
        }
        private NodeView FindNodeView(Node node)
        {
            return GetNodeByGuid(node.guid) as NodeView;
        }
        
        private static readonly Dictionary<string, Type> TypeCache = new();
        private static Type TypeFromName(string name)
        {
            // Verifica si el tipo ya está en caché.
            if (TypeCache.TryGetValue(name, out var cachedType))
            {
                return cachedType;
            }

            // Si no está en caché, realiza la búsqueda.
            var types = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(asm => asm.GetTypes())
                .Where(type => type.Name.StartsWith(name) || (type.Name.EndsWith("NodeView") && type.Name.StartsWith(name)))
                .ToList();

            // Encuentra el primer tipo que sea una subclase de NodeView.
            var type = types.FirstOrDefault(type => type.IsSubclassOf(typeof(NodeView)));

            // Almacena en caché para usos futuros.
            if (type != null)
            {
                TypeCache[name] = type;
            }

            return type;
        }

        private void ParentFromEdge(Edge edge)
        {
            var parentView = edge.output.node as NodeView;
            var childView = edge.input.node as NodeView;

            DialogueContainer.AddChild(new SingleConnection(parentView?.node, edge.output, new EdgeConnection(edge)), childView?.node);

            edge.AddManipulator(new DoubleClickable(evt =>
            {
                OnDoubleClickEdge(edge, evt);
            }));
        }
        
        #endregion

    }
}
