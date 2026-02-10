using System;
using UnityEditor;
using UnityEngine;
using Dialogue_System.Nodes;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System;
using DialogueSystem.Nodes.Logic;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes.Input.Basic;
using Dialogue_System.Nodes.Math.Basic;
using UnityEditor.Experimental.GraphView;
using Direction = UnityEditor.Experimental.GraphView.Direction;
using Node = Dialogue_System.Nodes.Node;


public class NodeSearchWindow : ScriptableObject, ISearchWindowProvider
{
    private DialogueSystemWindow _window;
    private DialogueView _graphView;
    private Texture2D _indentationIcon;

    public Port port; 
    private readonly List<Type> _flowNodes = new();
    private readonly List<Type> _inputNodes = new();
    private readonly List<Type> _logicNodes = new();
    private readonly List<Type> _mathNodes = new();
    private int _totalCount;

    private List<SearchTreeEntry> _tree;

    public void Configure(DialogueView graphView)
    {
        if (EditorWindow.focusedWindow is not DialogueSystemWindow window) return;
        
        _window = window;
        _graphView = graphView;

        //Transparent 1px indentation icon as a hack
        _indentationIcon = new Texture2D(1, 1);
        _indentationIcon.SetPixel(0, 0, new Color(0, 0, 0, 0));
        _indentationIcon.Apply();
    }

    //Crear arbol de busqueda de nodos dependiendo el tipo compatible
    public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext context)
    {
        return port == null ? NormalSearch() : Search();
    }
    
    //Lista de todos los nodos
    private List<SearchTreeEntry> NormalSearch()
    {
        var tree = new List<SearchTreeEntry>
        {
            new SearchTreeGroupEntry(new GUIContent("Create Node")),
            new SearchTreeGroupEntry(new GUIContent("Flow Node"), 1),
            new(new GUIContent("Dialogue", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<DialogueNode>()
            },
            new(new GUIContent("Branch", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<BranchNode>()
            },
            new(new GUIContent("Event", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<EventNode>()
            },
            new(new GUIContent("Value Change", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<ValueChangeNode>()
            },
            new(new GUIContent("Goto Start", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<GotoStartNode>()
            },
            new(new GUIContent("Goto End", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<GotoEndNode>()
            },
            new(new GUIContent("Wait For Condition", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<WaitForConditionNode>()
            },
            new(new GUIContent("Wait", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<WaitForTimeNode>()
            },
            new(new GUIContent("Debug", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<DebugLogNode>()
            },
            new SearchTreeGroupEntry(new GUIContent("Logic Node"), 1),
            new(new GUIContent("All", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<AllNode>()
            },
            new(new GUIContent("And", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<AndNode>()
            },
            new(new GUIContent("Any", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<AnyNode>()
            },
            new(new GUIContent("Comparison", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<ComparisonNode>()
            },
            new(new GUIContent("Is Infinite", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<IsInfiniteNode>()
            },
            new(new GUIContent("Is NaN", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<IsNaNNode>()
            },
            new(new GUIContent("Nand", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<NandNode>()
            },
            new(new GUIContent("Not", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<NotNode>()
            },
            new(new GUIContent("Or", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<OrNode>()
            },
            new SearchTreeGroupEntry(new GUIContent("Input Node"), 1),
            new(new GUIContent("Boolean", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<BooleanNode>()
            },
            new(new GUIContent("String", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<StringNode>()
            },
            new(new GUIContent("Int", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<IntNode>()
            },
            new(new GUIContent("Float", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<FloatNode>()
            },
            new(new GUIContent("Vector 2", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<Vector2Node>()
            },
            new(new GUIContent("Vector 3", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<Vector3Node>()
            },
            new(new GUIContent("Vector 4", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<Vector4Node>()
            },
            new(new GUIContent("Constant", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<ConstantNode>()
            },
            new(new GUIContent("Time", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<TimeNode>()
            },
            new(new GUIContent("Character", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<CharacterNode>()
            },
            new(new GUIContent("Color", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<ColorNode>()
            },
            new(new GUIContent("Event", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<EventValueNode>()
            },
            new SearchTreeGroupEntry(new GUIContent("Math Node"), 1),
            new(new GUIContent("Add", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<AddNode>()
            },
            new(new GUIContent("Divide", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<DivideNode>()
            },
            new(new GUIContent("Multiply", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<MultiplyNode>()
            },
            new(new GUIContent("Power", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<PowerNode>()
            },
            new(new GUIContent("Square", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<SquareNode>()
            },
            new(new GUIContent("Substract", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<SubstractNode>()
            },
            new(new GUIContent("Random", _indentationIcon))
            {
                level = 2,
                userData = CreateInstance<RandomNode>()
            }
        };

        return tree;
    }

    //Lista automatica segun puerto
    private List<SearchTreeEntry> Search()
    {
        var validNodes = NodeCompatibility.GetAllNodeViewTypes()
            .Where(nodeType => NodeCompatibility.MatchNodePortType(port.direction, TypeToPortType(port.portType), nodeType))
            .ToList();

        var tree = new List<SearchTreeEntry> { new SearchTreeGroupEntry(new GUIContent("Create Node")) };

        // Agrupar nodos por NodeType
        var groupedNodes = validNodes.GroupBy(NodeCompatibility.GetNodeType).ToDictionary(group => group.Key, group => group.ToList());

        foreach (var group in groupedNodes)
        {
            var nodeType = group.Key;
            var nodes = group.Value;

            if (nodes.Count > 0)
            {
                tree.Add(new SearchTreeGroupEntry(new GUIContent(nodeType + " Node"), 1));
                foreach (var node in nodes.OrderBy(n => n.Name))
                {
                    var tempNode = NodeCompatibility.GetTempNodeView(node);
                    var displayName = FormatDisplayName(node.Name, tempNode.GetPort(GetOppositeDirection(port.direction), port.portType)[0].portName);
                    tree.Add(new SearchTreeEntry(new GUIContent(displayName, _indentationIcon))
                    {
                        level = 2,
                        userData = NodeCompatibility.GetOrCreateNodeInstance(ViewToNodeType(tempNode.GetType()))
                    });
                }
            }
        }

        return tree;
    }

    
    private static string FormatDisplayName(string originalName, string portName)
    {
        // Elimina el sufijo "Node" si está presente y reemplaza los nombres camelCase o PascalCase por palabras separadas.
        var formattedName = originalName.EndsWith("Node") 
            ? originalName.Substring(0, originalName.Length - "Node".Length) 
            : originalName;

        // Inserta espacios antes de las mayúsculas en medio de la cadena (ignora el primer carácter).
        for (var i = 1; i < formattedName.Length; i++)
        {
            if (char.IsUpper(formattedName[i]))
            {
                formattedName = formattedName.Insert(i, " ");
                i++; // Salta el espacio que acabas de agregar.
            }
        }

        // Opcional: Agrega información adicional, como el nombre del puerto.
        if (!string.IsNullOrEmpty(portName))
        {
            formattedName += ": " + portName;
        }

        // Elimina cualquier espacio adicional al principio si está presente.
        if (formattedName.StartsWith(" ")) 
        {
            formattedName = formattedName.TrimStart();
        }

        return formattedName;
    }
    
    private List<SearchTreeEntry> GenerateEntries(List<SearchTreeEntry> old, List<Type> nodes, int level, NodeType type)
    {
        if (level > 1 && nodes.Count > 0)
            old.Add(new SearchTreeGroupEntry(new GUIContent(type + " Node"), 1));

        nodes = nodes.OrderBy(view => ViewToNodeType(view).Name).ToList();
        
        foreach (var n in nodes)
        {
            var nodeType = ViewToNodeType(n);
            var tempNode = NodeCompatibility.GetTempNodeView(n);
            
            var displayName = nodeType.Name;

            var lettersToChange = new List<char>();
            for (var i = 1; i < nodeType.Name.Length; i++)
            {
                var c = nodeType.Name[i];
                
                if (!char.IsUpper(c)) continue;
                if (lettersToChange.Contains(c)) continue;
                
                lettersToChange.Add(c);
            }

            displayName =
                lettersToChange.Aggregate(displayName, (current, c) => current.Replace(c.ToString(), " " + c));

            displayName = displayName.Replace(" Node", "");
            
            displayName += $": {tempNode.GetPort(GetOppositeDirection(port.direction), port.portType)[0].portName}";
            if (displayName[0] == ' ') displayName = displayName.Remove(0, 1);

            old.Add(new SearchTreeEntry(new GUIContent(displayName, _indentationIcon))
            {
                level = level,
                userData = CreateInstance(nodeType)
            });
        }

        return old;
    }
    
    private static Dictionary<string, Type> _viewToNodeTypeCache = new();

    private static Type ViewToNodeType(Type nodeView)
    {
        var nodeName = nodeView.Name.Replace("View", "");

        if (_viewToNodeTypeCache.TryGetValue(nodeName, out var nodeType)) return nodeType;
        
        nodeType = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(asm => asm.GetTypes())
            .FirstOrDefault(type => type.Name.StartsWith(nodeName) && !type.IsAbstract && type.IsSubclassOf(typeof(Node)));

        if (nodeType != null)  _viewToNodeTypeCache[nodeName] = nodeType;
        

        return nodeType;
    }

    
    public static List<Type> GetAllNodeTypes(Type nodeType)
    {
        var types = AppDomain.CurrentDomain.GetAssemblies()
            // All types in loaded assemblies
            .SelectMany(asm => asm.GetTypes())
            // Return first match
            .Where(type => type.Name.EndsWith("NodeView") && type.Name.Length > 4 && !type.IsAbstract &&
                           type.IsSubclassOf(nodeType))
            .ToList();
        
        return types;
    }

    private static Direction GetOppositeDirection(Direction direction)
    {
        return direction == Direction.Input ? Direction.Output : Direction.Input;
    }
    
    public static PortType TypeToPortType(Type type)
    {
        if (type == typeof(Flow))
        {
            return PortType.Flow;
        }

        if (type == typeof(string))
        {
            return PortType.String;
        }

        if (type == typeof(bool))
        {
            return PortType.Bool;
        }

        if (type == typeof(Character))
        {
            return PortType.Character;
        }

        if (type == typeof(DialogueEvent))
        {
            return PortType.DialogueEvent;
        }

        if (type == typeof(float) || type == typeof(int))
        {
            return PortType.Float;
        }

        if (type == typeof(Vector2) || type == typeof(Vector3) || type == typeof(Vector4))
        {
            return PortType.Vector2;
        }

        if (type == typeof(Color32))
        {
            return PortType.Color32;
        }

        return PortType.Flow;
    }

    //Al seleccionar una opción
    public bool OnSelectEntry(SearchTreeEntry searchTreeEntry, SearchWindowContext context)
    {
        //Editor window-based mouse position
        var window = EditorWindow.GetWindow<DialogueSystemWindow>();
        _graphView ??= window.rootVisual.Q<DialogueView>();
        
        var mousePosition = window.rootVisual.ChangeCoordinatesTo(window.rootVisual.parent,
            context.screenMousePosition - window.position.position);
        
        //Coger posicion local del raton 
        var graphMousePosition = _graphView.contentViewContainer.WorldToLocal(mousePosition);

        if (searchTreeEntry.userData == null) return true;
        
        _graphView.CreateNode(searchTreeEntry.userData.GetType(), graphMousePosition, port);

        return true;
    }
}
