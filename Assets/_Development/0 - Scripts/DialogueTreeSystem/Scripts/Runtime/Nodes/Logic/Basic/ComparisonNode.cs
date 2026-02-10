using System.ComponentModel;
using Dialogue_System.Nodes;
using Sirenix.OdinInspector;

namespace DialogueSystem.Nodes.Logic
{
    public enum Comparison
    {
        [Description("Equal")]
        Equal,
        [Description("Not Equal")]
        NotEqual,
        [Description("Less")]
        Less,
        [Description("Less Or Equal")]
        LessOrEqual,
        [Description("Greater")]
        Greater,
        [Description("Greater Or Equal")]
        GreaterOrEqual
    }
    
    [Description("Comparison")]
    public class ComparisonNode : LogicNode
    {
        public Comparison comparison;

        [Button]
        public override bool GetLogicValue()
        { 
            var aInput = GetConnection(PortDirection.Input)[0] as SingleConnection;
            var bInput = GetConnection(PortDirection.Input)[1] as SingleConnection;
            
            var aNode = aInput.node;
            var bNode = bInput.node;

            if (aNode != null)
            {
                return CompareValues(aNode, bNode, false);
            }

            if (bNode != null)
            {
                return CompareValues(bNode, aNode, true);
            }
            
            return false;
        }

        private bool CompareValues(Node aNode, Node bNode, bool inverted)
        {
            var aValue = GetFloatNodeValue(aNode);
            var bValue = GetFloatNodeValue(bNode);
            
            return !inverted ? CompareFloat(aValue, bValue) : CompareFloat(bValue, aValue);
        }

        
        private bool CompareFloat(float a, float b)
        {
            return comparison switch
            {
                Comparison.Equal => a == b,
                Comparison.NotEqual => a != b,
                Comparison.Less => a < b,
                Comparison.LessOrEqual => a <= b,
                Comparison.Greater => a > b,
                Comparison.GreaterOrEqual => a >= b,
                _ => false
            };
        }

        protected override void CloneNode(Node node)
        {
            var cNode = node as ComparisonNode;
            if (cNode == null) return;

            comparison = cNode.comparison;
        }
    }
}