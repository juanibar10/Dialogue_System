using System;
using Dialogue_System.Editor.Windows;
using UnityEditor.Experimental.GraphView;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public abstract class BidirectionNodeView : NodeView
    {
        protected BidirectionNodeView(Node node, DialogueView view) : base(node,view) { }

        protected override void GeneratePorts(Port.Capacity inputCapacity, Port.Capacity outputCapacity, Type inputType, Type outputType)
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, inputCapacity, inputType);
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, outputCapacity, outputType);
        }
        
        
        protected override void GeneratePorts(string inputName, string outputName, Port.Capacity inputCapacity, Port.Capacity outputCapacity, Type inputType, Type outputType)
        {
            CreatePort(inputName, inputContainer, Orientation.Horizontal, Direction.Input, inputCapacity, inputType);
            CreatePort(outputName, outputContainer, Orientation.Horizontal, Direction.Output, outputCapacity, outputType);
        }
        
        
    }
}