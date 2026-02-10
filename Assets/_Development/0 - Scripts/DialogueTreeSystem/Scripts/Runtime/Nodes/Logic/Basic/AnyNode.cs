using System.ComponentModel;
using Dialogue_System.Nodes;
using Dialogue_System.Nodes.Input;

namespace DialogueSystem.Nodes.Logic
{
    [Description("Any")]
    public class AnyNode : LogicNode
    {
        public override bool GetLogicValue()
        { 
            var input = GetConnection(PortDirection.Input)[0] as MultiConnection;
            var returnValue = false;

            foreach (var connection in input.connections)
            {
                if (!GetValueFromNode(connection.node)) continue;
                returnValue = true;
            }
            
            return returnValue;
        }

        private bool GetValueFromNode(Node n)
        {
            if (n == null) return false;

            return n switch
            {
                ValueNode valueNode => !valueNode.IsDefault(),
                RandomNode randomNode => randomNode.ReturnValue<float>() != default,
                _ => false
            };
        }
    }
}