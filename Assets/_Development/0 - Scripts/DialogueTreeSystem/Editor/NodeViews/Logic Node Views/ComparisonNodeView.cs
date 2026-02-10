using Dialogue_System.Editor.Windows;
using Dialogue_System.Nodes;
using DialogueSystem.Nodes.Logic;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;
using Node = Dialogue_System.Nodes.Node;

namespace DialogueSystem.Editor.NodeViews
{
    public class ComparisonNodeView : BidirectionNodeView
    {
        private EnumField _comparisonField;
        
        public ComparisonNodeView(Node node, DialogueView view) : base(node, view)
        {
            title = "Comparison";
            
            nodeType = NodeType.Logic;
            GeneratePorts();

            if (node == null) return;
            
            var comparisonNode = node as ComparisonNode;
            
            _comparisonField = new EnumField();
            _comparisonField.Init(Comparison.Equal);
            _comparisonField.value = comparisonNode.comparison;
            
            _comparisonField.RegisterValueChangedCallback(evt =>
            {
                comparisonNode.comparison = (Comparison)evt.newValue;
            });
            
            mainContainer.Add(_comparisonField);
        }

        protected override void GeneratePorts()
        {
            CreatePort("A", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(float));
            CreatePort("B", inputContainer, Orientation.Horizontal, Direction.Input, Port.Capacity.Single, typeof(float));
            CreatePort("Output", outputContainer, Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(bool));
        }
        
        protected override void OnValuesChanged()
        {
            if (node == null) return;
            var n = node as ComparisonNode;
            _comparisonField?.SetValueWithoutNotify(n.comparison);
        }
    }
}