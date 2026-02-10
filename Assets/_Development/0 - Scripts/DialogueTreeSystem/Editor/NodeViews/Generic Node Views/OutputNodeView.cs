using System;
using Dialogue_System.Editor.Windows;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public abstract class OutputNodeView : NodeView
    {
        protected OutputNodeView(Node node, DialogueView view) : base(node, view)
        {
            topContainer.Remove(inputContainer);
        }
        
        protected override void GeneratePorts(Port.Capacity portCapacity, Type type)
        {
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, portCapacity, type);
        }
    }
}