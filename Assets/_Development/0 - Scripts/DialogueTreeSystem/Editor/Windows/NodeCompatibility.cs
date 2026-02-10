using System;
using System.Collections.Generic;
using System.Linq;
using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using DialogueSystem.Editor.NodeViews;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using Node = Dialogue_System.Nodes.Node;

[InitializeOnLoad]
public static class NodeCompatibility
{
    private static readonly Dictionary<Type, NodePortTypes> _NodePortTypes;
    private static readonly Dictionary<Type, NodeType> _NodeTypes;
    private static readonly Dictionary<Type, NodeView> _AllNodeViews;

    static NodeCompatibility()
    {
        var graphView = new DialogueView(true);
        
        var allNodes = NodeSearchWindow.GetAllNodeTypes(typeof(NodeView));
        allNodes.Remove(typeof(RootNodeView));
        allNodes.Remove(typeof(EmptyNodeView));
        
        _NodePortTypes = new Dictionary<Type, NodePortTypes>();
        _NodeTypes = new Dictionary<Type, NodeType>();
        _AllNodeViews = new Dictionary<Type, NodeView>();

        foreach (var nodeType in allNodes)
        {
            var node = (NodeView)Activator.CreateInstance(nodeType, null, graphView);
            
            _AllNodeViews.Add(nodeType, node);
            _NodePortTypes.Add(nodeType, node.nodePortTypes);
            _NodeTypes.Add(nodeType, node.nodeType);
        }
    }    
    
    public static bool MatchNodePortType(Direction direction, PortType portType, Type nodeType)
    {
        var nodePortType = _NodePortTypes[nodeType];
        
        switch (direction)
        {
            case Direction.Input:
            {
                if (nodePortType.outputTypes != null)
                    return nodePortType.outputTypes.Contains(portType);
                
                break;
            }
            case Direction.Output:
            {
                if (nodePortType.inputTypes != null)
                    return nodePortType.inputTypes.Contains(portType);
                break;
            }
            default: return false;
        }

        return false;
    }

    public static bool MatchNodeType(Type type, NodeType nodeType)
    {
        return _NodeTypes[type] == nodeType;
    }

    public static NodeType GetNodeType(Type nodeViewType)
    {
        return _NodeTypes.TryGetValue(nodeViewType, out var nodeType) ? nodeType : NodeType.Flow;
    }

    public static NodeView GetTempNodeView(Type type)
    {
        return _AllNodeViews[type];
    }

    public static List<Type> GetAllNodeViewTypes()
    {
        return _AllNodeViews.Keys.ToList();
    }
    
    public static List<NodeView> GetAllNodeView()
    {
        return _AllNodeViews.Values.ToList();
    }
    
    private static readonly Dictionary<Type, Node> NodeCache = new();

    public static Node GetOrCreateNodeInstance(Type nodeType)
    {
        if (NodeCache.TryGetValue(nodeType, out var instance)) return instance;
        
        instance = (Node)ScriptableObject.CreateInstance(nodeType);
        NodeCache[nodeType] = instance;
        return instance;
    }
}