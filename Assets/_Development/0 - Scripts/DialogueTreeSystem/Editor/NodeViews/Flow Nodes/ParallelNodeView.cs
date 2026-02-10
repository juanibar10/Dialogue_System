using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class ParallelNodeView : BidirectionNodeView
    {
        private Toggle _toggle;
        
        public ParallelNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Parallel Node";
            
            GeneratePorts();
            nodeType = NodeType.Flow;
            
            if (node == null) return;
            var n = node as ParallelNode;
            if (n == null) return;
            
            //Field
            _toggle = new Toggle
            {
                value = n.isParallel,
                style =
                {
                    paddingTop = 5,
                    paddingBottom = 5,
                    paddingLeft = 5,
                    paddingRight = 5,
                    marginTop = 5,
                    marginLeft = 5,
                    marginBottom = 5,
                    marginRight = 5,
                    backgroundColor = new StyleColor(new Color32(30, 30, 30, 255)),
                },
                label = "Is Parallel"
            };

            _toggle.RegisterValueChangedCallback(evt =>
            {
                n.isParallel = evt.newValue;
            });
            
            mainContainer.Add(_toggle);
        }

        protected override void GeneratePorts()
        {
            CreatePort("Input", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(Flow));
            
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(Flow));
            CreatePort("Parallel Nodes", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Multi, typeof(Flow));
        }
        
        protected override void OnValuesChanged()
        {
            var n = node as ParallelNode;
            if (n == null) return;
            
            _toggle.value = n.isParallel;
        }
    }
}