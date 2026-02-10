using System;
using Dialogue_System.Editor.Windows;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public abstract class InputNodeView : NodeView
    {
        protected InputNodeView(Node node, DialogueView view) : base(node, view)
        {
            topContainer.Remove(outputContainer);
        }

        protected override void GeneratePorts(Port.Capacity portCapacity, Type type)
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, portCapacity, type);
        }
    }
}